using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository.Repositories {
    public class MovieTagRepository : BaseRepository<MovieTag>, IMovieTagRepository {
        public override IEnumerable<MovieTag> GetAllByParentId(Guid parentId) {
            return DataContainer<MovieTag>.Get().Where(mt => mt.MovieId.Equals(parentId));
        }
    }
}