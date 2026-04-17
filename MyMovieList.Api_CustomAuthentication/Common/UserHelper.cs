using System;
using System.Linq;
using System.Security.Claims;

namespace MyMovieList.Api_CustomAuthentication.Common {
    public static class UserHelper {
        public static Guid GetUserId(this ClaimsPrincipal user) {
            string userId = user.Claims.FirstOrDefault().Value;

            if (string.IsNullOrWhiteSpace(userId))
                return default;

            return Guid.Parse(userId);
        }
    }
}