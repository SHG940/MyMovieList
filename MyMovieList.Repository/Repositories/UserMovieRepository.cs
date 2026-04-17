using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository.Repositories {
    public class UserMovieRepository : BaseRepository<UserMovie>, IUserMovieRepository {
        public override IEnumerable<UserMovie> GetAllByParentId(Guid parentId)
            => DataContainer<UserMovie>.Get().Where(um => um.MovieListId.Equals(parentId));

        public IEnumerable<UserMovie> GetByUserId(Guid userId)
            => DataContainer<UserMovie>.Get().Where(um => um.UserId.Equals(userId));
    }
}