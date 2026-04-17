using System;
using System.ComponentModel.DataAnnotations;

namespace MyMovieList.Common.Dto {
    public class AddUserMovieRequest {
        [Required]
        public Guid MovieId { get; set; }

        [Required]
        public Guid ListId { get; set; }

        public Guid UserId { get; set; }
    }
}