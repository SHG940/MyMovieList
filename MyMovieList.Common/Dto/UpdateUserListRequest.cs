using System;
using System.ComponentModel.DataAnnotations;

namespace MyMovieList.Common.Dto {
    public class UpdateUserListRequest {
        [Required]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Required]
        public string ListName { get; set; }
    }
}