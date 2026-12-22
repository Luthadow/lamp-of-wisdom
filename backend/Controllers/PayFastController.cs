using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/payments/payfast")]
public class PayFastController : ControllerBase
{
    private readonly IPayFastService _payFastService;

    public PayFastController(IPayFastService payFastService)
    {
        _payFastService = payFastService;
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
    /// Blocks payment initiation until commercial approval and durable transaction persistence are configured.
    /// </summary>
    [HttpPost("initiate")]
    [ProducesResponseType(typeof(PaymentInitiationResult), StatusCodes.Status403Forbidden)]
    public IActionResult InitiatePayment([FromBody] PaymentInitiationRequest request)
    {
        if (!IsCurrentUser(request.LearnerId))
        {
            return Forbid();
        }

        var result = _payFastService.InitiatePayment(request);
        if (!result.IsPermitted)
        {
            return StatusCode(StatusCodes.Status403Forbidden, result);
        }
        return Ok(result);
    }

    /// <summary>
    /// Payment callbacks remain unavailable until durable transaction processing is configured.
    /// </summary>
    [HttpPost("itn")]
    [AllowAnonymous]
    [Consumes("application/x-www-form-urlencoded", "application/json")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult ProcessItn()
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Payment callbacks are unavailable until provider validation and transaction persistence are configured."
        });
    }

    /// <summary>
    /// Transaction history remains unavailable until a durable payment ledger is configured.
    /// </summary>
    [HttpGet("transactions")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetTransactions()
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Transaction history is unavailable until a durable payment ledger is configured."
        });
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
    /// Cart persistence remains unavailable until a durable customer-cart store is configured.
    /// </summary>
    [HttpPost("cart/save")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult SaveCart([FromBody] CartCalculationRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.LearnerId))
        {
            return BadRequest(new { Error = "LearnerId is required for authenticated cart persistence." });
        }

        if (!IsCurrentUser(request.LearnerId))
        {
            return Forbid();
        }

        // Validate payload quantities: Reject negative or excessive quantities
        foreach (var item in request.AddOns ?? new List<CartItemDto>())
        {
            if (item.Quantity < 0 || item.Quantity > 1000)
            {
                return BadRequest(new { Error = $"Invalid quantity '{item.Quantity}' for add-on '{item.ServiceKey}'. Quantity must be between 0 and 1000." });
            }
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Cart persistence is unavailable until a durable customer-cart store is configured."
        });
    }

    /// <summary>
    /// Cart retrieval remains unavailable until a durable customer-cart store is configured.
    /// </summary>
    [HttpGet("cart/user/{learnerId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetUserCart(string learnerId, [FromQuery] string? callerLearnerId = null)
    {
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return BadRequest(new { Error = "LearnerId parameter is required." });
        }

        if (!IsCurrentUser(learnerId) ||
            (!string.IsNullOrWhiteSpace(callerLearnerId) && !string.Equals(callerLearnerId.Trim(), learnerId.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { Error = "Forbidden: Unauthorised cross-customer cart retrieval rejected." });
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Cart retrieval is unavailable until a durable customer-cart store is configured."
        });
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
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GetLaunchGateDetails()
    {
        var details = _payFastService.GetLaunchGateDetails();
        return Ok(details);
    }

    /// <summary>
    /// Reports which pre-flight dependencies have not yet been verified.
    /// </summary>
    [HttpPost("launch-gate/preflight")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(PreflightCheckResultDto), StatusCodes.Status200OK)]
    public IActionResult RunPreflightChecks()
    {
        var result = _payFastService.RunPreflightChecks();
        return Ok(result);
    }

    /// <summary>
    /// Launch-gate approvals remain unavailable until backed by a durable audit workflow.
    /// </summary>
    [HttpPost("launch-gate/signoff")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult SignOffRequirement([FromQuery] string requirementKey, [FromQuery] bool approved, [FromQuery] string ownerId = "Platform Owner")
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Launch-gate approvals are disabled until they are backed by a durable audit workflow."
        });
    }

    private bool IsCurrentUser(string userId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrWhiteSpace(currentUserId) &&
            string.Equals(currentUserId, userId?.Trim(), StringComparison.Ordinal);
    }
}
