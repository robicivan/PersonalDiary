using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace PersonalDiary.Services
{
    /// <summary>
    /// Reads the authenticated user from the server-side cookie-backed auth state.
    /// There is no browser storage copy of authentication state to race with rendering.
    /// </summary>
    public sealed class UserContextService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public UserContextService(AuthenticationStateProvider authenticationStateProvider)
        {
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<int?> GetUserIdAsync()
        {
            var state = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var claim = state.User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(claim, out var userId) && userId > 0
                ? userId
                : null;
        }

        public async Task<string?> GetUsernameAsync()
        {
            var state = await _authenticationStateProvider.GetAuthenticationStateAsync();
            return state.User.Identity?.IsAuthenticated == true
                ? state.User.Identity.Name
                : null;
        }
    }
}
