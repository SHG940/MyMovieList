using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using MyMovieList.Api_CustomAuthentication.Authenticator;
using MyMovieList.Api_CustomAuthentication.Common;
using System;

namespace MyMovieList.Api_CustomAuthentication {
    public class Startup {
        public Startup(IConfiguration configuration) {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services) {
            services.AddControllers();
            services.DependencySolve();
            services.SetupBasicAuthenticator();
            AddSwagger(services);
        }

        private void AddSwagger(IServiceCollection services) {
            services.AddSwaggerGen(o => {
                string version = "v1";
                string projectName = "MyMovieList";

                o.SwaggerDoc(version, new OpenApiInfo {
                    Title = $"{projectName} {version}",
                    Version = version,
                    Description = $"{projectName} API",
                    Contact = new OpenApiContact {
                        Name = projectName,
                        Email = string.Empty,
                        Url = new Uri("https://mymovielist.com/")
                    }
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
            if (env.IsDevelopment()) {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseSwagger();
            app.UseSwaggerUI(c => {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyMovieList API V1");
            });

            app.UseRouting();
            app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => endpoints.MapControllers());

            // Load data
            // This can be used on a service or somewhere else, I do it here, to load all the data on startup
            Initializer.InitializeData();
        }
    }
}