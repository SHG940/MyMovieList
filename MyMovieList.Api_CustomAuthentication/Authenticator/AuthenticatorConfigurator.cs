using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace MyMovieList.Api_CustomAuthentication.Authenticator {
    public static class AuthenticatorConfigurator {
        public static IServiceCollection SetupBasicAuthenticator(this IServiceCollection services) {
            services.AddCors();
            services.AddAuthentication("BasicAuthentication")
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticatorHandler>("BasicAuthentication", null);

            return services;
        }
    }
}
