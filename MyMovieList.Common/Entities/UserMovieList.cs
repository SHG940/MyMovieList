using System;
using System.Collections.Generic;

namespace MyMovieList.Common.Entities {
    public class UserMovieList : EntityBase {
        public Guid UserId { get; set; }
        public string ListName { get; set; }
        public IEnumerable<UserMovie> Movies { get; set; }
    }
}