// Controllers/MoviesController.cs
using CineMas.Data;
using CineMas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMas.Controllers
{
    //[Authorize(Roles = "Admin")] // Si quieres restringir solo a Admin, activa esto
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Listado público (sin login)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchString, string genre, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentGenre"] = genre;

            var genres = await _context.Movies
                .Select(m => m.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
            ViewBag.Genres = genres;

            var moviesQuery = _context.Movies
                .Include(m => m.Ratings)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
                moviesQuery = moviesQuery.Where(m => m.Title.Contains(searchString));

            if (!string.IsNullOrWhiteSpace(genre))
                moviesQuery = moviesQuery.Where(m => m.Genre == genre);

            moviesQuery = moviesQuery.OrderBy(m => m.Title);

            int pageSize = 6;
            var model = await PaginatedList<Movie>.CreateAsync(moviesQuery, pageNumber ?? 1, pageSize);
            return View(model);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies
                .Include(m => m.Ratings)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // Crear película (si luego lo restringes a admin)
        // GET: Movies/Create
        [Authorize] // opcional, si quieres que solo usuarios logueados creen
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] // opcional
        public async Task<IActionResult> Create(Movie movie, IFormFile? PosterFile)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            try
            {
                // Manejo de poster
                if (PosterFile != null && PosterFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "posters");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(PosterFile.FileName)}";
                    var savePath = Path.Combine(uploadsFolder, fileName);

                    using var stream = new FileStream(savePath, FileMode.Create);
                    await PosterFile.CopyToAsync(stream);

                    movie.PosterPath = $"/images/posters/{fileName}";
                }
                else
                {
                    movie.PosterPath = "/images/posters/placeholder.png";
                }

                movie.CreatedAt = DateTime.UtcNow;

                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Película registrada con éxito 🎬";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al registrar la película: " + ex.Message;
                return View(movie);
            }
        }


        // Editar (requiere login)
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, Movie movie, IFormFile? PosterFile)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .SelectMany(kvp => kvp.Value.Errors.Select(e => (Key: kvp.Key, Error: e.ErrorMessage)))
                    .Select(x => $"{x.Key}: {x.Error}")
                    .ToList();

                TempData["ErrorMessage"] = "Errores de validación: " + string.Join(" | ", errors);
                return View(movie);
            }

            try
            {
                var existingMovie = await _context.Movies.FindAsync(id);
                if (existingMovie == null) return NotFound();

                // Solo actualizamos campos editables
                existingMovie.Title = movie.Title;
                existingMovie.Synopsis = movie.Synopsis;
                existingMovie.Director = movie.Director;
                existingMovie.Genre = movie.Genre;
                // 👇 No reasignamos CreatedAt para evitar problemas de formato

                if (PosterFile != null && PosterFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "posters");
                    Directory.CreateDirectory(uploadsFolder);
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(PosterFile.FileName)}";
                    var savePath = Path.Combine(uploadsFolder, fileName);
                    using var stream = new FileStream(savePath, FileMode.Create);
                    await PosterFile.CopyToAsync(stream);

                    if (!string.IsNullOrEmpty(existingMovie.PosterPath) && !existingMovie.PosterPath.EndsWith("placeholder.png"))
                    {
                        var old = Path.Combine(_env.WebRootPath, existingMovie.PosterPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                    }

                    existingMovie.PosterPath = $"/images/posters/{fileName}";
                }

                var saved = await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✅ Cambios realizados con éxito (registros modificados: {saved})";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Movies.Any(e => e.Id == movie.Id)) return NotFound();
                else throw;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al guardar: " + ex.Message;
                return View(movie);
            }
        }

        // Eliminar (podrías proteger con [Authorize] si lo deseas)
        // GET: Movies/Delete
        [Authorize] // solo usuarios logueados pueden eliminar
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                TempData["ErrorMessage"] = "No se encontró la película a eliminar.";
                return RedirectToAction(nameof(Index));
            }

            // Usar transacción breve para seguridad
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1) Eliminar ratings asociados para evitar errores por FK
                var relatedRatings = _context.Ratings.Where(r => r.MovieId == id);
                if (await relatedRatings.AnyAsync())
                {
                    _context.Ratings.RemoveRange(relatedRatings);
                    await _context.SaveChangesAsync();
                }

                // 2) Borrar archivo poster si existe y no es placeholder
                if (!string.IsNullOrEmpty(movie.PosterPath) && !movie.PosterPath.EndsWith("placeholder.png"))
                {
                    var full = Path.Combine(_env.WebRootPath, movie.PosterPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
                }

                // 3) Eliminar la película
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Película eliminada correctamente";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Error al eliminar la película: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }


        // Mostrar página de gráfica
        [AllowAnonymous]
        public IActionResult Grafica()
        {
            return View();
        }

        // Endpoint para devolver datos de promedio de calificaciones en JSON
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetRatingsData()
        {
            var data = await _context.Movies
                .Include(m => m.Ratings)
                .Select(m => new
                {
                    title = m.Title,
                    average = m.Ratings.Any() ? m.Ratings.Average(r => r.Value) : 0
                })
                .ToListAsync();

            return Json(data);
        }

    }
}
