using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Sfa.Api.Hubs;

[Authorize]
public class SfaHub : Hub
{
}