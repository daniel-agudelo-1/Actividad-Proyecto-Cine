//using CineMas.Data;
//using CineMas.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace CineMas.Controllers
//{
//    public class PeliculasController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public PeliculasController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Peliculas/Index
//        public async Task<IActionResult> Index(string searchString, string genre)
//        {
//            var peliculas = from m in _context.Movies
//                            select m;

//            // Filtro por nombre
//            if (!string.IsNullOrEmpty(searchString))
//            {
//                peliculas = peliculas.Where(s => s.Title.Contains(searchString));
//            }

//            // Filtro por género
//            if (!string.IsNullOrEmpty(genre))
//            {
//                peliculas = peliculas.Where(x => x.Genre == genre);
//            }

//            return View(await peliculas.ToListAsync());
//        }

//        // GET: Peliculas/Create
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Peliculas/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Movie movie)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(movie);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(movie);
//        }

//        // GET: Peliculas/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var movie = await _context.Movies.FindAsync(id);
//            if (movie == null) return NotFound();

//            return View(movie);
//        }

//        // POST: Peliculas/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Movie movie)
//        {
//            if (id != movie.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                _context.Update(movie);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(movie);
//        }

//        // GET: Peliculas/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var movie = await _context.Movies
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (movie == null) return NotFound();

//            return View(movie);
//        }

//        // POST: Peliculas/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var movie = await _context.Movies.FindAsync(id);
//            _context.Movies.Remove(movie);
//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
