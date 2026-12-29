using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/classroom/sessions/{sessionId:guid}/lesson")]
public sealed class ClassroomLessonController : ControllerBase
{
    private readonly IClassroomLessonWorkflowService _lessons;

    public ClassroomLessonController(IClassroomLessonWorkflowService lessons)
    {
        _lessons = lessons;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ClassroomLessonWorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetWorkspace(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _lessons.GetWorkspaceAsync(
                User.GetAuthenticatedUserId()!,
                User.IsInRole(PlatformRoleCodes.PlatformOwner),
                sessionId,
                cancellationToken));

    [HttpPut("plan")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomLessonWorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SavePlan(
        Guid sessionId,
        [FromBody] SaveClassroomLessonPlanRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _lessons.SavePlanAsync(
            User.GetAuthenticatedUserId()!,
            sessionId,
            request,
            cancellationToken));

    [HttpPost("publish")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomLessonWorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> PublishPlan(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _lessons.PublishPlanAsync(
            User.GetAuthenticatedUserId()!,
            sessionId,
            cancellationToken));

    [HttpPost("questions")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(ClassroomLessonWorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SubmitQuestion(
        Guid sessionId,
        [FromBody] SubmitClassroomLessonQuestionRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _lessons.SubmitQuestionAsync(
            User.GetAuthenticatedUserId()!,
            sessionId,
            request,
            cancellationToken));

    private async Task<IActionResult> ExecuteAsync(
        Func<Task<ClassroomLessonWorkspaceResponse>> operation)
    {
        try
        {
            return Ok(await operation());
        }
        catch (ClassroomWorkflowException exception)
        {
            return Problem(
                statusCode: exception.StatusCode,
                title: exception.Title,
                detail: exception.Message);
        }
    }
}
