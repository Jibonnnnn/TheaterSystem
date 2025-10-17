using ForMidtermsExamination.Validations;
using System.ComponentModel.DataAnnotations;

namespace ForMidtermsExamination.Entities
{
    public class Genres
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must fill the {0} field.")]
        [StringLength(maximumLength: 10)]
        [FirstLetterUpperCase]
        public string Name { get; set; } = null!;
    }
}
