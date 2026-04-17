using System;

namespace MyMovieList.Common.Entities {
    public class MovieName : EntityBase {
        public Guid MovieId { get; set; }
        public string CountryCode { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
    }
}