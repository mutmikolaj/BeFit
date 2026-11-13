using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
        [Display(Name = "Czas rozpoczęcia")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Data zakończenia jest wymagana.")]
        [Display(Name = "Czas zakończenia")]
        public DateTime EndTime { get; set; }

        
        public string? UserId { get; set; }
        
        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

       
        public List<PerformedExercise> PerformedExercises { get; set; } = new();
    }
}