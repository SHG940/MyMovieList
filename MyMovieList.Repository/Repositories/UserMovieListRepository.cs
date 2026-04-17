using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository.Repositories {
    public class UserMovieListRepository : BaseRepository<UserMovieList>, IUserMovieListRepository {
        public override IEnumerable<UserMovieList> GetAllByParentId(Guid parentId) {
            return DataContainer<UserMovieList>.Get().Where(uml => uml.UserId.Equals(parentId));
        }
    }
}