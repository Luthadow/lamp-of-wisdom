namespace LampOfWisdom.Backend.Models;

public class DemoAuthRequestDto
{
    public string RequestedRole { get; set; } = "learner";
    public string Environment { get; set; } = "staging";
}

public class DemoAuthUserDto
{
    public string Id { get; set; } = "demo-learner";
    public string Name { get; set; } = "Lamp Demo Learner";
    public string Email { get; set; } = "demo.learner@lampofwisdom.com";
    public string Role { get; set; } = "learner";
    public string Grade { get; set; } = "Grade 12";
    public string School { get; set; } = "Parktown Boys' High School";
    public List<string> Subjects { get; set; } = new() { "Mathematics", "Physical Sciences", "Accounting" };
    public string Avatar { get; set; } = "https://api.dicebear.com/7.x/avataaars/svg?seed=learner";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DemoAuthResponseDto
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = "Demo session established successfully.";
    public string Token { get; set; } = "demo_session_token_authenticated";
    public string Destination { get; set; } = "/learner/dashboard";
    public DemoAuthUserDto User { get; set; } = new();
    public List<string> AuditEvents { get; set; } = new()
    {
        "DemoAccessRequested",
        "DemoAccessValidated",
        "DemoSessionCreated",
        "DemoAccountResolved",
        "LearnerDashboardInitialized"
    };
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
