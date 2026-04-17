using MyMovieList.Common.Common.Attributes;
using System.ComponentModel.DataAnnotations;

namespace MyMovieList.Common.Entities {
    [EntityName("Users")]
    public class User : EntityBase {
        [Required]
        [RegularExpression(@"\w+\@\w+\.\w{2,}", ErrorMessage = "Invalid email address")]
        public string UserName { get; set; }

        [Required]
        [StringLength(int.MaxValue, MinimumLength = 10)]
        [RegularExpression(@"((\w+)?(\!|\@|\#|\?|\])(\w+)?)", ErrorMessage = "Password must contains at least one of the following characeres: !, @, #, ? or ]")]
        public string Password { get; set; }
    }
}