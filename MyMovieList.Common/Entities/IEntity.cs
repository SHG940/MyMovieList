using System;

namespace MyMovieList.Common.Entities {
    public interface IEntity {
        Guid? Id { get; set; }
    }
}