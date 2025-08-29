using System.Net;
using System.Net.Http.Json;
using PermissionAuth.AriMessages;
using PermissionAuth.Auth;

namespace PermissionAuth.Tests.AriMessages;

[NotInParallel]
public class RetryAriMessagesScenario
{
    [ClassDataSource<WebAppFactory>(Shared = SharedType.PerTestSession)]
    public required WebAppFactory WebAppFactory { get; init; }
    
    [Test]
    public async Task WhenRequesterNotLoggedIn_UnauthorizedIsReturned()
    {
        // Arrange
        var client = WebAppFactory.CreateClient();
        
        var request = new AriMessagesController.RetryRequest(Guid.CreateVersion7());
        
        // Act
        var response = await client.PostAsJsonAsync(Endpoints.Retry, request);

        // Assert
        await Assert
            .That(response.StatusCode)
            .IsEqualTo(HttpStatusCode.Unauthorized);
    }
    
    [Test]
    public async Task WhenRequesterDoesNotHaveInvitePermission_ForbiddenIsReturned()
    {
        // Arrange
        var client = WebAppFactory.CreateAuthorizedClient();

        var request = new AriMessagesController.RetryRequest(Guid.CreateVersion7());
        
        // Act
        var response = await client.PostAsJsonAsync(Endpoints.Retry, request);

        // Assert
        await Assert
            .That(response.StatusCode)
            .IsEqualTo(HttpStatusCode.Forbidden);
    }
    
    [Test]
    public async Task WhenRequesterIsAuthorized_Ar()
    {
        // Arrange
        var request = new AriMessagesController.RetryRequest(Guid.CreateVersion7());

        var client = WebAppFactory.CreateAuthorizedClient(Permissions.AriMessagesRetry);

        // Act
        var response = await client.PostAsJsonAsync(Endpoints.Retry, request);
        
        // Assert
        await Assert
            .That(response.StatusCode)
            .IsEqualTo(HttpStatusCode.OK);
    }
    
    private static class Endpoints
    {
        public const string Retry = "/AriMessages/retry";
    }
}