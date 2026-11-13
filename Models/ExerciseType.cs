using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków.")]
        [Display(Name = "Nazwa ćwiczenia", Description = "Wpisz ogólną nazwę ćwiczenia (np. Wyciskanie sztangi)")]
        public string Name { get; set; } = string.Empty;
    }
}