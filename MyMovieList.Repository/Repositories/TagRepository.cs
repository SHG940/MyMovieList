using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Repositories {
    public class TagRepository : BaseRepository<Tag>, ITagRepository {
        public override IEnumerable<Tag> GetAllByParentId(Guid parentId) => throw new NotImplementedException();
    }
}