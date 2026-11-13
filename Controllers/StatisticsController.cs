using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize] // Tylko zalogowani widzą statystyki
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var fourWeeksAgo = DateTime.Now.AddDays(-28); 

            
            var recentSessions = await _context.TrainingSessions
                .Include(ts => ts.PerformedExercises)
                .ThenInclude(pe => pe.ExerciseType)
                .Where(ts => ts.UserId == userId && ts.StartTime >= fourWeeksAgo)
                .ToListAsync();

            
            var stats = recentSessions
                .SelectMany(ts => ts.PerformedExercises)
                .GroupBy(pe => pe.ExerciseType!.Name)
                .Select(g => new 
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                    TotalReps = g.Sum(pe => pe.Sets * pe.Reps),
                    AverageWeight = g.Average(pe => pe.Weight),
                    MaxWeight = g.Max(pe => pe.Weight)
                })
                .ToList();

            
            ViewBag.Stats = stats;

            return View();
        }
    }
}