[HttpGet]
public async Task < IActionResult > TopMoviesJson()
{
    var data = await _context.Movies
        .Select(m => new { m.Title, Avg = m.Ratings.Any() ? m.Ratings.Average(r => r.Value) : 0 })
        .OrderByDescending(x => x.Avg).Take(10).ToListAsync();
    return Ok(data);
}
