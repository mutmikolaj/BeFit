using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class PerformedExercise
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        [Required]
        [Display(Name = "Rodzaj ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }

        [Required(ErrorMessage = "Podaj obciążenie.")]
        [Range(0, 500, ErrorMessage = "Obciążenie musi być w przedziale 0-500 kg.")]
        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Podaj liczbę serii.")]
        [Range(1, 50, ErrorMessage = "Musisz wykonać przynajmniej 1 serię.")]
        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Required(ErrorMessage = "Podaj liczbę powtórzeń.")]
        [Range(1, 200, ErrorMessage = "Liczba powtórzeń musi być z przedziału 1-200.")]
        [Display(Name = "Liczba powtórzeń (w serii)")]
        public int Reps { get; set; }
    }
}