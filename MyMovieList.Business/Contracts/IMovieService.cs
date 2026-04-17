using MyMovieList.Common.Common.Pagination;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Business.Contracts {
    public interface IMovieService {
        IEnumerable<Movie> GetPaginated(Pagination pagination);
        Movie GetById(Guid movieId);
    }
}