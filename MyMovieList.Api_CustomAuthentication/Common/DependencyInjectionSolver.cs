using Microsoft.Extensions.DependencyInjection;
using MyMovieList.Business.Services;
using MyMovieList.Business.Contracts;
using MyMovieList.Repository.Contracts;
using MyMovieList.Repository.Repositories;

namespace MyMovieList.Api_CustomAuthentication.Common {
    public static class DependencyInjectionSolver {
        public static IServiceCollection DependencySolve(this IServiceCollection services) {
            // Repositories dependencies
            services
                .AddSingleton<IUserRepository, UserRepository>()
                .AddSingleton<IMovieNameRepository, MovieNameRepository>()
                .AddSingleton<IMovieRepository, MovieRepository>()
                .AddSingleton<ITagRepository, TagRepository>()
                .AddSingleton<IUserMovieListRepository, UserMovieListRepository>()
                .AddSingleton<IUserMovieRepository, UserMovieRepository>()
                .AddSingleton<IMovieTagRepository, MovieTagRepository>()
                // Business dependencies
                .AddSingleton<IUserService, UserService>()
                .AddSingleton<IMovieService, MovieService>()
                .AddSingleton<IUserMovieListService, UserMovieListService>()
                .AddSingleton<IUserMovieService, UserMovieService>();

            return services;
        }
    }
}
