using System;

namespace MyMovieList.Common.Entities {
    public class MovieTag : EntityBase {
        public Guid MovieId { get; set; }
        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }
}