using System;

namespace MyMovieList.Common.Entities {
    public class UserMovie : EntityBase {
        public Guid MovieListId { get; set; }
        public Guid MovieId { get; set; }
        public Guid UserId { get; set; }
        public Movie Movie { get; set; }
        public int MyRate { get; set; }
    }
}