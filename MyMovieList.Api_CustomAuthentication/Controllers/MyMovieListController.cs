using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieList.Api_CustomAuthentication.Common;
using MyMovieList.Business.Contracts;
using MyMovieList.Common.Dto;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Api_CustomAuthentication.Controllers {
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class MyMovieListController : ControllerBase {
        private readonly IUserMovieListService movieListService;

        public MyMovieListController(IUserMovieListService movieListService) {
            this.movieListService = movieListService;
        }

        [HttpGet]
        public IActionResult GetUserLists() {
            Guid userId = User.GetUserId();

            if (userId == default)
                return Unauthorized();

            IEnumerable<UserMovieList> lists = movieListService.GetList(userId);

            return Ok(lists);
        }

        [HttpPost]
        public IActionResult CreateList(CreateUserListRequest request) {
            if (!ModelState.IsValid)
                return BadRequest();

            Guid userId = User.GetUserId();

            if (userId == default)
                return Unauthorized();

            request.UserId = userId;

            return Ok(movieListService.CreateList(request));
        }

        [HttpPut]
        public IActionResult UpdateList(UpdateUserListRequest request) {
            if (!ModelState.IsValid)
                return BadRequest();

            Guid userId = User.GetUserId();

            if (userId == default)
                return Unauthorized();

            request.UserId = userId;

            return Ok(movieListService.UpdateList(request));
        }

        [HttpDelete]
        [Route("{listId}")]
        public IActionResult DeleteList(Guid listId) {
            movieListService.DeleteList(listId);

            return Ok();
        }

        #region [UserMovie actions]
        [HttpPost]
        [Route("AddMovie")]
        public IActionResult AddMovie(AddUserMovieRequest request) {
            if (!ModelState.IsValid)
                return BadRequest();

            Guid userId = User.GetUserId();

            if (userId == default)
                return Unauthorized();

            request.UserId = userId;

            return Ok(movieListService.AddMovie(request));
        }

        [HttpDelete]
        [Route("RemoveMovie/{userMovieId}")]
        public IActionResult DeleteMovie(Guid userMovieId) {
            movieListService.DeleteMovie(userMovieId);

            return Ok();
        }
        #endregion
    }
}