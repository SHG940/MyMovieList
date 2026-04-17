using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Business.Contracts {
    public interface IUserMovieService {
        IEnumerable<UserMovie> GetMoviesByListId(Guid listId);
        IEnumerable<UserMovie> GetMoviesByUserId(Guid userId);
    }
}
