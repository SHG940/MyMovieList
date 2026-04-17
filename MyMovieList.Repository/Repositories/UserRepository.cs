using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Repositories {
    public class UserRepository : BaseRepository<User>, IUserRepository {
        public override IEnumerable<User> GetAllByParentId(Guid parentId) => throw new NotImplementedException();
    }
}