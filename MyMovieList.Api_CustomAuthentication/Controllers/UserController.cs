using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieList.Api_CustomAuthentication.Models;
using MyMovieList.Business.Contracts;
using MyMovieList.Common.Common;
using MyMovieList.Common.Entities;
using System;

namespace MyMovieList.Api_CustomAuthentication.Controllers {
    [ApiController]
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class UserController : ControllerBase {
        private readonly IUserService userService;

        public UserController(IUserService registerUser) {
            this.userService = registerUser;
        }

        [HttpPost]
        [Route("register")]
        public IActionResult RegisterUser(User user) {
            if (!ModelState.IsValid)
                return BadRequest();

            Guid generatedUserId = SafeExecutor.Execute(() => userService.RegisterUser(user));

            return Ok(generatedUserId);
        }

        [HttpPost]
        [Route("Authenticate")]
        public IActionResult Login(AuthenticateModel user) {
            if (!ModelState.IsValid)
                return BadRequest();

            User registeredUser = userService.Authenticate(user.UserName, user.Password);

            return Ok(registeredUser);
        }
    }
}