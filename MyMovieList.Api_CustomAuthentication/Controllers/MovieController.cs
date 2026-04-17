using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieList.Business.Contracts;
using MyMovieList.Common.Common;
using MyMovieList.Common.Common.Pagination;
using MyMovieList.Common.Entities;
using System.Collections.Generic;

namespace MyMovieList.Api_CustomAuthentication.Controllers {
    [ApiController]
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class MovieController : ControllerBase {
        private readonly IMovieService movieService;

        public MovieController(IMovieService movieService) {
            this.movieService = movieService;
        }

        [HttpPost]
        [Route("GetAllPaginated")]
        public IActionResult GetPaginated(Pagination pagination) {
            if (!ModelState.IsValid)
                return BadRequest();

            IEnumerable<Movie> movies = SafeExecutor.Execute(() => movieService.GetPaginated(pagination));

            return Ok(movies);
        }
    }
}