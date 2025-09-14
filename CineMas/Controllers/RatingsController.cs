// Controllers/RatingsController.cs
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using CineMas.Data;
using CineMas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMas.Controllers
{
    [Route("[controller]/[action]")]
    public class RatingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RatingsController(ApplicationDbContext context) => _context = context;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int MovieId, int Value)
        {
            if (Value < 1 || Value > 5)
            {
                TempData["ErrorMessage"] = "La calificación debe estar entre 1 y 5.";
                return RedirectToAction("Index", "Movies");
            }

            var movieExists = await _context.Movies.AnyAsync(m => m.Id == MovieId);
            if (!movieExists)
            {
                TempData["ErrorMessage"] = "La película seleccionada no existe.";
                return RedirectToAction("Index", "Movies");
            }

            // 👤 Obtener ID del usuario (si está logueado)
            string? userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                : null;

            if (userId != null)
            {
                // 🔒 Usuarios logueados → solo 1 voto por película
                var existing = await _context.Ratings
                    .FirstOrDefaultAsync(r => r.MovieId == MovieId && r.UserId == userId);

                if (existing != null)
                {
                    existing.Value = Value;
                    existing.CreatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.Ratings.Add(new Rating
                    {
                        MovieId = MovieId,
                        Value = Value,
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else
            {
                // 🌐 Usuario anónimo → siempre se agrega un nuevo voto
                _context.Ratings.Add(new Rating
                {
                    MovieId = MovieId,
                    Value = Value,
                    UserId = null,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "¡Gracias por calificar esta película!";

            return RedirectToAction("Index", "Movies");
        }
    }
}
