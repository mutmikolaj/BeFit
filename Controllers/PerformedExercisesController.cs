using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PerformedExercises
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            //  ćwiczenia, które należą do użytkownika
            var applicationDbContext = _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.TrainingSession!.UserId == userId);
                
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: PerformedExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession!.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // GET: PerformedExercises/Create
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Lista sesji zablokowana 
            var userSessions = _context.TrainingSessions.Where(t => t.UserId == userId).ToList();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime");
            
            return View();
        }

        // POST: PerformedExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Zabezpieczenie
            var sessionBelongsToUser = await _context.TrainingSessions
                .AnyAsync(t => t.Id == performedExercise.TrainingSessionId && t.UserId == userId);

            if (!sessionBelongsToUser)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                _context.Add(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var userSessions = _context.TrainingSessions.Where(t => t.UserId == userId).ToList();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // GET: PerformedExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession!.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            var userSessions = _context.TrainingSessions.Where(t => t.UserId == userId).ToList();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // POST: PerformedExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            if (id != performedExercise.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sessionBelongsToUser = await _context.TrainingSessions
                .AnyAsync(t => t.Id == performedExercise.TrainingSessionId && t.UserId == userId);

            if (!sessionBelongsToUser)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(performedExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformedExerciseExists(performedExercise.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            var userSessions = _context.TrainingSessions.Where(t => t.UserId == userId).ToList();
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);
            return View(performedExercise);
        }

        // GET: PerformedExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession!.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // POST: PerformedExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession!.UserId == userId);

            if (performedExercise != null)
            {
                _context.PerformedExercises.Remove(performedExercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PerformedExerciseExists(int id)
        {
            return _context.PerformedExercises.Any(e => e.Id == id);
        }
    }
}