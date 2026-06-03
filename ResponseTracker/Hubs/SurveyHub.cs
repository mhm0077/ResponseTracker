using Microsoft.AspNetCore.SignalR;

namespace ResponseTracker.Hubs;

public class SurveyHub : Hub
{
    public async Task JoinAdminGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
    }
}
