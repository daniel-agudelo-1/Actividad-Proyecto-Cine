// CineMas/CineMas/Controllers/RankingController.cs
using System.Linq;
using System.Threading.Tasks;
using CineMas.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMas.Controllers
{
    [Authorize]
    public class RankingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RankingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ranking = await _context.Movies
                .Select(m => new
                {
                    Movie = m,
                    Avg = m.Ratings.Any() ? m.Ratings.Average(r => r.Value) : 0,
                    Count = m.Ratings.Count()
                })
                .OrderByDescending(x => x.Avg)
                .ThenByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            return View(ranking);
        }
    }
}
