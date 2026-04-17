using System.ComponentModel.DataAnnotations;

namespace MyMovieList.Common.Common.Pagination {
    public class Pagination {
        [Required]
        public int CurrentPage { get; set; } = 1;

        [Required]
        public int PageSize { get; set; } = 5;
    }
}