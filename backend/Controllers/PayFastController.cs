using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/payments/payfast")]
public class PayFastController : ControllerBase
{
    private readonly IPayFastService _payFastService;
    private readonly ILogger<PayFastController> _logger;

    public PayFastController(IPayFastService payFastService, ILogger<PayFastController> logger)
    {
        _payFastService = payFastService;
        _logger = logger;
    }

    /// <summary>
    /// Returns redacted summary of PayFast configuration (no raw secrets exposed).
    /// </summary>
    [HttpGet("config")]
    [ProducesResponseType(typeof(PayFastRedactedSummary), StatusCodes.Status200OK)]
    public IActionResult GetRedactedConfig()
    {
        var summary = _payFastService.GetSanitizedConfigurationSummary();
        return Ok(summary);
    }

    /// <summary>
    /// Initiates Sandbox payment request (Enforces commercial launch gate - BLOCKED by policy).
    /// </summary>
    [HttpPost("initiate")]
    [ProducesResponseType(typeof(PaymentInitiationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentInitiationResult), StatusCodes.Status403Forbidden)]
    public IActionResult InitiatePayment([FromBody] PaymentInitiationRequest request)
    {
        var result = _payFastService.InitiatePayment(request);
        if (!result.IsPermitted)
        {
            return StatusCode(StatusCodes.Status403Forbidden, result);
        }
        return Ok(result);
    }

    /// <summary>
    /// Processes Instant Transaction Notification (ITN) webhook from PayFast.
    /// </summary>
    [HttpPost("itn")]
    [Consumes("application/x-www-form-urlencoded", "application/json")]
    [ProducesResponseType(typeof(ItnVerificationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ItnVerificationResult), StatusCodes.Status400BadRequest)]
    public IActionResult ProcessItn()
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (Request.HasFormContentType)
        {
            foreach (var kvp in Request.Form)
            {
                dict[kvp.Key] = kvp.Value.ToString();
            }
        }
        else
        {
            // Fallback for JSON body testing
            using var reader = new StreamReader(Request.Body);
            var body = reader.ReadToEndAsync().Result;
            if (!string.IsNullOrWhiteSpace(body) && body.TrimStart().StartsWith("{"))
            {
                try
                {
                    var jsonDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(body);
                    if (jsonDict != null)
                    {
                        foreach (var kvp in jsonDict)
                        {
                            dict[kvp.Key] = kvp.Value;
                        }
                    }
                }
                catch
                {
                    // Ignore JSON parse errors
                }
            }
        }

        var verificationResult = _payFastService.ProcessItnNotification(dict);
        if (!verificationResult.IsValid)
        {
            return BadRequest(verificationResult);
        }

        return Ok(verificationResult);
    }

    /// <summary>
    /// Queries transaction ledger store.
    /// </summary>
    [HttpGet("transactions")]
    [ProducesResponseType(typeof(IEnumerable<PaymentTransactionRecord>), StatusCodes.Status200OK)]
    public IActionResult GetTransactions()
    {
        var records = _payFastService.GetTransactionRecords();
        return Ok(records);
    }

    /// <summary>
    /// Returns status of all 5 commercial launch switches (All BLOCKED).
    /// </summary>
    [HttpGet("gate-status")]
    public IActionResult GetGateStatus()
    {
        var result = _payFastService.ValidateCommercialGate("subscriptionPaymentActivation");
        return Ok(new
        {
            allSwitchesBlocked = result.AllSwitchesBlocked,
            switchKey = result.SwitchKey,
            isPermitted = result.IsPermitted,
            reason = result.Reason
        });
    }

    /// <summary>
    /// Returns authoritative universal add-on catalogue with unit prices.
    /// </summary>
    [HttpGet("catalogue")]
    [ProducesResponseType(typeof(IEnumerable<AddOnCatalogueItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetCatalogue()
    {
        var items = _payFastService.GetAddOnCatalogue();
        return Ok(items);
    }

    /// <summary>
    /// Calculates subscription subtotal, add-on line items, 15% VAT, and plan restrictions authoritatively on backend.
    /// </summary>
    [HttpPost("cart")]
    [ProducesResponseType(typeof(CartCalculationResultDto), StatusCodes.Status200OK)]
    public IActionResult CalculateCart([FromBody] CartCalculationRequestDto request)
    {
        var result = _payFastService.CalculateCart(request);
        return Ok(result);
    }

    /// <summary>
    /// Saves customer cart to server-side store mapped to authenticated learner identity.
    /// </summary>
    [HttpPost("cart/save")]
    [ProducesResponseType(typeof(CartCalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult SaveCart([FromBody] CartCalculationRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.LearnerId))
        {
            return BadRequest(new { Error = "LearnerId is required for authenticated cart persistence." });
        }

        // Validate payload quantities: Reject negative or excessive quantities
        foreach (var item in request.AddOns ?? new List<CartItemDto>())
        {
            if (item.Quantity < 0 || item.Quantity > 1000)
            {
                return BadRequest(new { Error = $"Invalid quantity '{item.Quantity}' for add-on '{item.ServiceKey}'. Quantity must be between 0 and 1000." });
            }
        }

        var result = _payFastService.SaveCustomerCart(request.LearnerId, request);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves authenticated customer cart from server-side store with customer isolation.
    /// </summary>
    [HttpGet("cart/user/{learnerId}")]
    [ProducesResponseType(typeof(CartCalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetUserCart(string learnerId, [FromQuery] string? callerLearnerId = null)
    {
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return BadRequest(new { Error = "LearnerId parameter is required." });
        }

        // Customer Isolation Enforcement: If callerLearnerId is provided and does not match, reject cross-customer query
        if (!string.IsNullOrWhiteSpace(callerLearnerId) && !string.Equals(callerLearnerId.Trim(), learnerId.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { Error = "Forbidden: Unauthorised cross-customer cart retrieval rejected." });
        }

        var cart = _payFastService.GetCustomerCart(learnerId);
        if (cart == null)
        {
            return NotFound(new { Error = $"No saved cart found for learner identity '{learnerId}'." });
        }
        return Ok(cart);
    }

    /// <summary>
    /// Returns the reconciled R1,184/month Custom Premium reference cart calculation.
    /// </summary>
    [HttpGet("cart/reference")]
    [ProducesResponseType(typeof(CartCalculationResultDto), StatusCodes.Status200OK)]
    public IActionResult GetReferenceCart()
    {
        var result = _payFastService.GetApprovedCustomPremiumReferenceCart();
        return Ok(result);
    }

    /// <summary>
    /// Returns commercial launch gate status, switches, and requirement sign-offs.
    /// </summary>
    [HttpGet("launch-gate/details")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GetLaunchGateDetails()
    {
        var details = _payFastService.GetLaunchGateDetails();
        return Ok(details);
    }

    /// <summary>
    /// Executes pre-flight diagnostics across all backend services, DB, LiveKit, OpenAI, and PayFast.
    /// </summary>
    [HttpPost("launch-gate/preflight")]
    [ProducesResponseType(typeof(PreflightCheckResultDto), StatusCodes.Status200OK)]
    public IActionResult RunPreflightChecks()
    {
        var result = _payFastService.RunPreflightChecks();
        return Ok(result);
    }

    /// <summary>
    /// Records platform owner sign-off on a commercial launch requirement.
    /// </summary>
    [HttpPost("launch-gate/signoff")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult SignOffRequirement([FromQuery] string requirementKey, [FromQuery] bool approved, [FromQuery] string ownerId = "Platform Owner")
    {
        var result = _payFastService.SignOffRequirement(requirementKey, approved, ownerId);
        return Ok(result);
    }
}
