param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Debug'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http

$backendPath = Split-Path -Parent $PSScriptRoot
$assemblyPath = Join-Path $PSScriptRoot "..\bin\$Configuration\net10.0\LampOfWisdom.Backend.dll"
$assemblyPath = [System.IO.Path]::GetFullPath($assemblyPath)
$testDatabaseUrl = [Environment]::GetEnvironmentVariable('LAMP_TEST_DATABASE_URL')
if ([string]::IsNullOrWhiteSpace($testDatabaseUrl)) {
    throw 'Set LAMP_TEST_DATABASE_URL to a disposable local PostgreSQL URL with the existing test schema. This script never applies migrations.'
}

$testDatabaseUri = $null
if (-not [Uri]::TryCreate($testDatabaseUrl, [UriKind]::Absolute, [ref]$testDatabaseUri) -or
    $testDatabaseUri.Scheme -notin @('postgres', 'postgresql')) {
    throw 'LAMP_TEST_DATABASE_URL must be a PostgreSQL URL using a loopback host and a test-qualified database name.'
}

$testDatabaseName = [Uri]::UnescapeDataString($testDatabaseUri.AbsolutePath.Trim('/'))
if (-not $testDatabaseUri.IsLoopback -or
    [string]::IsNullOrWhiteSpace($testDatabaseName) -or
    -not ($testDatabaseName.Contains('_test_', [StringComparison]::OrdinalIgnoreCase) -or
        $testDatabaseName.EndsWith('_test', [StringComparison]::OrdinalIgnoreCase))) {
    throw 'LAMP_TEST_DATABASE_URL must use a loopback host and a database name containing "_test_" or ending in "_test".'
}

if (-not (Test-Path -LiteralPath $assemblyPath)) {
    throw "Backend assembly not found for $Configuration/net10.0. Build the backend before running this smoke test."
}

$port = Get-Random -Minimum 20000 -Maximum 40000
$baseUrl = "http://127.0.0.1:$port"

function New-TestPassword {
    $bytes = New-Object -TypeName byte[] -ArgumentList 32
    $generator = [Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $generator.GetBytes($bytes)
        return [Convert]::ToBase64String($bytes) + '!aA1'
    }
    finally {
        $generator.Dispose()
    }
}

function ConvertTo-Base64Url {
    param([byte[]] $Bytes)
    return [Convert]::ToBase64String($Bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_')
}

function New-RoleToken {
    param([Parameter(Mandatory)] [string] $Role)

    $header = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes('{"alg":"HS256","typ":"JWT"}'))
    $now = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
    $payloadJson = @{
        iss = 'lamp-of-wisdom'
        aud = 'lamp-of-wisdom-web'
        sub = "authorization-test-$Role"
        role = $Role
        nbf = $now
        exp = [DateTimeOffset]::UtcNow.AddMinutes(5).ToUnixTimeSeconds()
    } | ConvertTo-Json -Compress
    $payload = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes($payloadJson))
    $unsignedToken = "$header.$payload"
    $hmac = [Security.Cryptography.HMACSHA256]::new([Text.Encoding]::UTF8.GetBytes($testSigningKey))
    try {
        $signature = ConvertTo-Base64Url ($hmac.ComputeHash([Text.Encoding]::UTF8.GetBytes($unsignedToken)))
    }
    finally {
        $hmac.Dispose()
    }
    return "$unsignedToken.$signature"
}

$ownerEmail = "owner-$([guid]::NewGuid().ToString('N'))@example.invalid"
$ownerPassword = New-TestPassword
$testSigningKey = New-TestPassword
$stdoutPath = Join-Path $env:TEMP "lamp-auth-test-$([guid]::NewGuid().ToString('N')).out"
$stderrPath = Join-Path $env:TEMP "lamp-auth-test-$([guid]::NewGuid().ToString('N')).err"
$server = $null
$client = $null
$savedEnvironment = @{}
$environmentValues = @{
    ASPNETCORE_ENVIRONMENT = 'Development'
    PORT = "$port"
    BOOTSTRAP_OWNER_EMAIL = $ownerEmail
    BOOTSTRAP_OWNER_PASSWORD = $ownerPassword
    JWT_SIGNING_KEY = $testSigningKey
    EMAIL_ENCRYPTION_KEY = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
    AiServices__OpenAiApiKey = 'test-only-not-a-real-key'
    DATABASE_URL = $testDatabaseUrl
}
$environmentNames = @(
    'ASPNETCORE_ENVIRONMENT',
    'PORT',
    'BOOTSTRAP_OWNER_EMAIL',
    'BOOTSTRAP_OWNER_PASSWORD',
    'JWT_SIGNING_KEY',
    'EMAIL_ENCRYPTION_KEY',
    'AiServices__OpenAiApiKey',
    'DATABASE_URL',
    'ConnectionStrings__DefaultConnection',
    'LAMP_TEST_DATABASE_URL',
    'STAGING_TEST_DATABASE_URL'
)

function Send-ApiRequest {
    param(
        [Parameter(Mandatory)] [string] $Path,
        [Parameter(Mandatory)] [string] $Method,
        [string] $Token,
        [object] $Body
    )

    $request = [System.Net.Http.HttpRequestMessage]::new(
        [System.Net.Http.HttpMethod]::new($Method),
        "$baseUrl$Path"
    )
    $request.Headers.TryAddWithoutValidation('Origin', 'https://lamp-wisdom-frontend-staging.up.railway.app') | Out-Null
    if ($Token) {
        $request.Headers.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer', $Token)
    }
    if ($null -ne $Body) {
        $json = ConvertTo-Json -InputObject $Body -Depth 10 -Compress
        $request.Content = [System.Net.Http.StringContent]::new($json, [System.Text.Encoding]::UTF8, 'application/json')
    }

    $response = $client.SendAsync($request).GetAwaiter().GetResult()
    $content = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    return [pscustomobject]@{
        StatusCode = [int]$response.StatusCode
        Content = $content
    }
}

function Assert-Status {
    param(
        [Parameter(Mandatory)] [string] $Name,
        [Parameter(Mandatory)] [int] $Expected,
        [Parameter(Mandatory)] [int] $Actual
    )

    if ($Actual -ne $Expected) {
        throw "$Name expected HTTP $Expected but received HTTP $Actual."
    }

    Write-Output "PASS $Name (HTTP $Actual)"
}

try {
    foreach ($name in $environmentNames) {
        $savedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
        [Environment]::SetEnvironmentVariable($name, $null, 'Process')
    }
    foreach ($entry in $environmentValues.GetEnumerator()) {
        [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value, 'Process')
    }

    $server = Start-Process -FilePath (Get-Command dotnet).Source `
        -ArgumentList @($assemblyPath) `
        -WorkingDirectory $backendPath `
        -RedirectStandardOutput $stdoutPath `
        -RedirectStandardError $stderrPath `
        -PassThru
}
finally {
    foreach ($name in $environmentNames) {
        [Environment]::SetEnvironmentVariable($name, $savedEnvironment[$name], 'Process')
    }
}

try {
    $handler = [System.Net.Http.HttpClientHandler]::new()
    $client = [System.Net.Http.HttpClient]::new($handler)
    $client.Timeout = [TimeSpan]::FromSeconds(5)

    $ready = $false
    for ($attempt = 0; $attempt -lt 40; $attempt++) {
        if ($server.HasExited) {
            throw 'The local backend exited before becoming ready; server logs were withheld.'
        }

        try {
            $probe = Send-ApiRequest -Path '/api/v1/admin/health' -Method 'GET'
            if ($probe.StatusCode -eq 401) {
                $ready = $true
                break
            }
        }
        catch {
            Start-Sleep -Milliseconds 500
        }
    }
    if (-not $ready) {
        throw 'The local backend did not become ready; server logs were withheld.'
    }

    $adminRequests = @(
        @{ Path = '/api/v1/admin/health'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/admin/launch-gate'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/admin/audit-logs'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/admin/preflight'; Method = 'POST'; Body = $null }
        @{ Path = '/api/v1/admin/launch-gate/signoff?requirementKey=test&approved=true'; Method = 'POST'; Body = $null }
        @{ Path = '/api/v1/admin/execute-action'; Method = 'POST'; Body = @{ actionName = 'test'; module = 'test' } }
    )

    foreach ($request in $adminRequests) {
        $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Body $request.Body
        Assert-Status -Name "Anonymous access $($request.Method) $($request.Path)" -Expected 401 -Actual $response.StatusCode
    }

    $learnerEmail = "learner-$([guid]::NewGuid().ToString('N'))@example.invalid"
    $learnerToken = New-RoleToken -Role 'learner'
    $learnerId = 'authorization-test-learner'

    foreach ($role in @('learner', 'parent', 'teacher', 'tutor', 'principal', 'district_admin')) {
        $token = if ($role -eq 'learner') { $learnerToken } else { New-RoleToken -Role $role }
        foreach ($request in $adminRequests) {
            $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Token $token -Body $request.Body
            Assert-Status -Name "$role access $($request.Method) $($request.Path)" -Expected 403 -Actual $response.StatusCode
        }
    }

    $ownerLogin = Send-ApiRequest -Path '/api/v1/auth/login' -Method 'POST' -Body @{
        email = $ownerEmail
        password = $ownerPassword
    }
    Assert-Status -Name 'Local owner bootstrap login' -Expected 200 -Actual $ownerLogin.StatusCode
    $ownerToken = ($ownerLogin.Content | ConvertFrom-Json).accessToken

    foreach ($request in $adminRequests) {
        $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Token $ownerToken -Body $request.Body
        $expected = switch -Regex ($request.Path) {
            '^/api/v1/admin/(health|launch-gate)$' { 200; break }
            '^/api/v1/admin/audit-logs$' { 503; break }
            '^/api/v1/admin/preflight$' { 200; break }
            '/launch-gate/signoff' { 503; break }
            '/execute-action$' { 501; break }
        }
        Assert-Status -Name "Owner access $($request.Method) $($request.Path)" -Expected $expected -Actual $response.StatusCode
    }

    $crossUserRequests = @(
        @{ Path = '/api/v1/academic/learner/profile/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/learner/profile/save'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/learner/credits/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/tutor/wallet/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/tutor/tax-policy/status/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/tutor/qualifications/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/tutor/performance/another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/learner/credits/threshold-evaluate?learnerId=another-user'; Method = 'POST'; Body = $null }
        @{ Path = '/api/v1/academic/results/submit'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/timetable/generate'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/global-careers/calculate'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/competition/generate'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/competition/submit'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/academic/parent/complaint'; Method = 'POST'; Body = @{ parentId = 'another-user' } }
        @{ Path = '/api/v1/academic/group-study/groups?learnerId=another-user'; Method = 'GET'; Body = $null }
        @{ Path = '/api/v1/academic/group-study/create'; Method = 'POST'; Body = @{ ownerUserId = 'another-user' } }
        @{ Path = '/api/v1/academic/group-study/join?learnerId=another-user'; Method = 'POST'; Body = $null }
        @{ Path = '/api/v1/academic/group-study/messages/send?senderUserId=another-user'; Method = 'POST'; Body = $null }
        @{ Path = '/api/v1/ai/completion'; Method = 'POST'; Body = @{ learnerId = 'another-user'; prompt = 'test' } }
        @{ Path = '/api/v1/ai/photosolver'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/ai/speech-to-text'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
        @{ Path = '/api/v1/ai/text-to-speech'; Method = 'POST'; Body = @{ learnerId = 'another-user' } }
    )
    foreach ($request in $crossUserRequests) {
        $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Token $learnerToken -Body $request.Body
        Assert-Status -Name "Cross-user access $($request.Method) $($request.Path)" -Expected 403 -Actual $response.StatusCode
    }

    $tutorToken = New-RoleToken -Role 'tutor'
    $tutorWallet = Send-ApiRequest -Path '/api/v1/academic/tutor/wallet/authorization-test-tutor' -Method 'GET' -Token $tutorToken
    Assert-Status -Name 'Tutor wallet data fails closed until a verified ledger exists' -Expected 503 -Actual $tutorWallet.StatusCode
    $tutorOtherWallet = Send-ApiRequest -Path '/api/v1/academic/tutor/wallet/another-user' -Method 'GET' -Token $tutorToken
    Assert-Status -Name 'Tutor denied another wallet' -Expected 403 -Actual $tutorOtherWallet.StatusCode
    $tutorWithdrawal = Send-ApiRequest -Path '/api/v1/academic/tutor/withdrawal/request?tutorId=authorization-test-tutor&amountZAR=100' -Method 'POST' -Token $tutorToken
    Assert-Status -Name 'Tutor withdrawal fails closed until payout controls are configured' -Expected 503 -Actual $tutorWithdrawal.StatusCode
    $mismatchedTutorAdmission = Send-ApiRequest -Path '/api/v1/classroom/admit' -Method 'POST' -Token $tutorToken -Body @{
        userId = 'another-user'
        role = 'tutor'
    }
    Assert-Status -Name 'Tutor denied mismatched classroom identity' -Expected 403 -Actual $mismatchedTutorAdmission.StatusCode
    $tutorAdmission = Send-ApiRequest -Path '/api/v1/classroom/admit' -Method 'POST' -Token $tutorToken -Body @{
        userId = 'authorization-test-tutor'
        role = 'tutor'
    }
    Assert-Status -Name 'Classroom admission fails closed until assignment is durable' -Expected 503 -Actual $tutorAdmission.StatusCode
    $learnerAdmission = Send-ApiRequest -Path '/api/v1/classroom/admit' -Method 'POST' -Token $learnerToken -Body @{
        userId = $learnerId
        role = 'tutor'
    }
    Assert-Status -Name 'Learner cannot request tutor classroom admission' -Expected 403 -Actual $learnerAdmission.StatusCode
    $ownerSessions = Send-ApiRequest -Path '/api/v1/classroom/sessions' -Method 'GET' -Token $ownerToken
    Assert-Status -Name 'Classroom sessions fail closed until durable storage exists' -Expected 503 -Actual $ownerSessions.StatusCode
    $checkout = Send-ApiRequest -Path "/api/v1/academic/library/checkout?learnerId=$learnerId&bookId=test-book" -Method 'POST' -Token $learnerToken
    Assert-Status -Name 'Library purchases fail closed until verified payment is configured' -Expected 503 -Actual $checkout.StatusCode
    $onboarding = Send-ApiRequest -Path '/api/v1/academic/tutor/onboard/initiate' -Method 'POST' -Token $learnerToken -Body @{
        tutorId = 'authorization-test-learner'
        fullName = 'Authorization Test Learner'
        email = $learnerEmail
    }
    Assert-Status -Name 'Tutor onboarding fails closed until verification and payment are configured' -Expected 503 -Actual $onboarding.StatusCode

    foreach ($path in @(
        '/api/v1/academic/tutor/earning/record',
        '/api/v1/academic/payout/wednesday/batch'
    )) {
        $response = Send-ApiRequest -Path $path -Method 'POST' -Token $learnerToken
        Assert-Status -Name "Learner denied financial mutation $path" -Expected 403 -Actual $response.StatusCode
    }

    foreach ($request in @(
        @{ Path = '/api/v1/academic/owner/financial-intelligence'; Method = 'GET' }
        @{ Path = '/api/v1/academic/tutor/earning/record'; Method = 'POST' }
        @{ Path = '/api/v1/academic/payout/wednesday/batch'; Method = 'POST' }
    )) {
        $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Token $ownerToken
        Assert-Status -Name "Owner financial data/action fails closed $($request.Path)" -Expected 503 -Actual $response.StatusCode
    }

    foreach ($request in @(
        @{ Path = '/api/v1/academic/owner/financial-intelligence'; Method = 'GET' }
        @{ Path = '/api/v1/ai/cleanup-reservations'; Method = 'POST' }
    )) {
        $response = Send-ApiRequest -Path $request.Path -Method $request.Method -Token $learnerToken
        Assert-Status -Name "Learner denied owner-only endpoint $($request.Path)" -Expected 403 -Actual $response.StatusCode
    }

    foreach ($invalidToken in @('not-a-jwt', 'Bearer.not.a.valid.jwt')) {
        $invalidResponse = Send-ApiRequest -Path '/api/v1/admin/health' -Method 'GET' -Token $invalidToken
        Assert-Status -Name 'Invalid JWT is rejected' -Expected 401 -Actual $invalidResponse.StatusCode
    }

    $expiredPayload = @{
        iss = 'lamp-of-wisdom'
        aud = 'lamp-of-wisdom-web'
        sub = 'authorization-test-expired'
        role = 'owner'
        nbf = [DateTimeOffset]::UtcNow.AddMinutes(-10).ToUnixTimeSeconds()
        exp = [DateTimeOffset]::UtcNow.AddMinutes(-5).ToUnixTimeSeconds()
    } | ConvertTo-Json -Compress
    $expiredHeader = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes('{"alg":"HS256","typ":"JWT"}'))
    $expiredPayloadEncoded = ConvertTo-Base64Url ([Text.Encoding]::UTF8.GetBytes($expiredPayload))
    $expiredUnsigned = "$expiredHeader.$expiredPayloadEncoded"
    $expiredHmac = [Security.Cryptography.HMACSHA256]::new([Text.Encoding]::UTF8.GetBytes($testSigningKey))
    try {
        $expiredSignature = ConvertTo-Base64Url ($expiredHmac.ComputeHash([Text.Encoding]::UTF8.GetBytes($expiredUnsigned)))
    }
    finally {
        $expiredHmac.Dispose()
    }
    $expiredToken = "$expiredUnsigned.$expiredSignature"
    $expiredResponse = Send-ApiRequest -Path '/api/v1/admin/health' -Method 'GET' -Token $expiredToken
    Assert-Status -Name 'Expired JWT is rejected' -Expected 401 -Actual $expiredResponse.StatusCode

    $learnerUsage = Send-ApiRequest -Path '/api/v1/ai/usage' -Method 'GET' -Token $learnerToken
    Assert-Status -Name 'Learner can query scoped AI usage' -Expected 200 -Actual $learnerUsage.StatusCode
    $usageRecords = @($learnerUsage.Content | ConvertFrom-Json)
    foreach ($record in $usageRecords) {
        $recordLearnerId = if ($null -ne $record) { $record.PSObject.Properties['LearnerId'].Value } else { $null }
        if (-not [string]::IsNullOrWhiteSpace($recordLearnerId) -and $recordLearnerId -ne $learnerId) {
            throw 'Learner AI usage response included a different learner identity.'
        }
    }
    Write-Output 'PASS Learner AI usage excludes other learner identities'
}
finally {
    if ($client) {
        $client.Dispose()
    }
    if ($server -and -not $server.HasExited) {
        Stop-Process -Id $server.Id -Force
    }
    Remove-Item -LiteralPath $stdoutPath, $stderrPath -Force -ErrorAction SilentlyContinue
}
