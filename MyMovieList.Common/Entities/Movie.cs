using System;
using System.Collections.Generic;

namespace MyMovieList.Common.Entities {
    public class Movie : EntityBase {
        public string Name { get; set; }
        public string Sinopsis { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public float ImdbRate { get; set; }
        public IEnumerable<MovieTag> Tags { get; set; }
        public IEnumerable<MovieName> OtherNames { get; set; }
    }
}