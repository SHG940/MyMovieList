using MyMovieList.Common.Entities;
using MyMovieList.Repository.Repositories;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Contracts {
    public interface IUserMovieRepository : IRepository<UserMovie> {
        IEnumerable<UserMovie> GetByUserId(Guid userId);
    }
}