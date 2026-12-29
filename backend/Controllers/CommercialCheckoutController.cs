using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/commerce")]
public sealed class CommercialCheckoutController(ILibraryRentalService rentals) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("catalogue")]
    [ProducesResponseType(typeof(CommercialCatalogueDto), StatusCodes.Status200OK)]
    public IActionResult GetCatalogue() => Ok(rentals.GetCommercialCatalogue());

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpGet("cart")]
    [ProducesResponseType(typeof(UnifiedCommercialCartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await rentals.GetUnifiedCartAsync(learnerId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return WorkflowError(exception);
        }
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpPut("cart/package")]
    [ProducesResponseType(typeof(UnifiedCommercialCartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectPackage(
        [FromBody] SelectCommercialPackageRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await rentals.SelectCommercialPackageAsync(
                learnerId,
                request?.PackageId,
                cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return WorkflowError(exception);
        }
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpPost("cart/add-ons")]
    [ProducesResponseType(typeof(UnifiedCommercialCartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SetAddOn(
        [FromBody] SetCommercialAddOnRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await rentals.SetCommercialAddOnAsync(learnerId, request, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return WorkflowError(exception);
        }
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpDelete("cart/add-ons/{productId}")]
    [ProducesResponseType(typeof(UnifiedCommercialCartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveAddOn(
        [FromRoute] string productId,
        [FromQuery] string? subjectId,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        try
        {
            return Ok(await rentals.RemoveCommercialAddOnAsync(
                learnerId,
                productId,
                subjectId,
                cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return WorkflowError(exception);
        }
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(UnifiedCheckoutOrderDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Checkout(
        [FromBody] UnifiedCheckoutOrderRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        try
        {
            var order = await rentals.CreateUnifiedOrderAsync(learnerId, request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, order);
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return WorkflowError(exception);
        }
    }

    private IActionResult WorkflowError(LibraryRentalWorkflowException exception) =>
        StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
}
