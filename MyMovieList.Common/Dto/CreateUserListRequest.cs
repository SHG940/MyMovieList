using System;
using System.ComponentModel.DataAnnotations;

namespace MyMovieList.Common.Dto {
    public class CreateUserListRequest {
        private const string defaultListName = "New List";

        public Guid UserId { get; set; }

        [Required]
        public string ListName { get; set; } = defaultListName;
    }
}