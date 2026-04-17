using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Repositories {
    public class MovieRepository : BaseRepository<Movie>, IMovieRepository {
        public override IEnumerable<Movie> GetAllByParentId(Guid parentId) => throw new NotImplementedException();
    }
}