using CineMas.Data;
using CineMas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace CineMas.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        // Inyectamos ApplicationDbContext
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // Traemos todas las películas de la BD
            var movies = _context.Movies.ToList();
            return View(movies);
        }

        public async Task<IActionResult> Privacy()
        {
            var movies = await _context.Movies
                .Include(m => m.Ratings)
                .ToListAsync();

            var ranking = movies
                .OrderByDescending(m => m.Ratings.Any() ? m.Ratings.Average(r => r.Value) : 0)
                .ThenBy(m => m.Title)
                .ToList();

            return View(ranking);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
