using Microsoft.AspNetCore.Mvc;
using PermissionAuth.Auth;

namespace PermissionAuth.AriMessages;

[ApiController]
[Route("[controller]")]
public class AriMessagesController : ControllerBase
{
    private readonly ILogger<AriMessagesController> _logger;

    public AriMessagesController(ILogger<AriMessagesController> logger)
    {
        _logger = logger;
    }

    [HttpPost("retry")]
    [HasPermission(Permissions.AriMessagesRetry)]
    public async Task<IActionResult> RetryAriMessageAsync([FromBody] RetryRequest request, CancellationToken cancellation = default)
    {
        await Task.Yield();
        
        _logger.LogInformation("Retrying '{Id}' AriMessage.", request.MessageId);
        
        return Ok();
    }

    public sealed record RetryRequest(Guid MessageId);
}