using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository.Repositories {
    public class MovieNameRepository : BaseRepository<MovieName>, IMovieNameRepository {
        public override IEnumerable<MovieName> GetAllByParentId(Guid parentId) {
            return DataContainer<MovieName>.Get().Where(mn => mn.MovieId.Equals(parentId));
        }
    }
}