using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
    private readonly AppDbContext _context;
    public MovieController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> GetMovies()
    {
        // GET http://localhost:5158/api/Movie

        var movies = await _context.Movies.ToListAsync();
        return movies != null ? Ok(movies) : NotFound();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovieById(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        return movie != null ? Ok(movie) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] Movie movie)
    {
        if (movie == null)
        {
            return BadRequest();
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateMovie([FromBody] Movie movie)
    {
        if (movie == null)
        {
            return BadRequest();
        }

        var movieExists = await _context.Movies.AnyAsync(m => m.Id == movie.Id);
        if (movieExists == false)
        {
            return NotFound();
        }

        _context.Movies.Update(movie);
        await _context.SaveChangesAsync();
        return Ok(movieExists);
    }

}
