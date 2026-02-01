using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

/* 
    All HttpGet methods follow a similar pattern:
    - Get a movie object (or list of objects, in the case of `Index`),
    - Pass the object (model) to the view

    The `Create` method passes an empty movie object to the `Create` view

    All methods that create, edit, delete, or modify data do it in the [HttpPost] 
    overload of the method.

    ===============================IMPORTANT========================================
    - Modifying data in an `HTTP GET` method is a security risk.
    - Modifying data in an `HTTP GET` method violates HTTP best practices and 
      the architectural REST pattern.
    - Performing a GET operation should be a safe operation that has no side effects
      and doesn't modify persisted data.
    ================================================================================
*/

namespace MvcMovie.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MvcMovieContext _context;

        public MoviesController(MvcMovieContext context)
        {
            _context = context;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string movieYear, string movieGenre, string searchString)
        {
            if (_context.Movie == null)
            {
                return Problem("Entity set 'MvcMovieContext.Movie' is null.");
            }

            // using LINQ to get list of all genres from db
            IQueryable<string> genreQuery = from m in _context.Movie
                                            orderby m.Genre
                                            select m.Genre;
            // this creates a LINQ query to select the movies
            // the query is only defined here, it has not been run against the db
            var movies = from m in _context.Movie
                         select m;

            /* ======================FILTER SEARCH LOGIC====================== */
            // if `searchString` contains a string the movies query is modified to filter on the value of the search string
            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s => s.Title!.ToUpper().Contains(searchString.ToUpper()));
            }

            if (!string.IsNullOrEmpty(movieGenre))
            {
                movies = movies.Where(x => x.Genre == movieGenre);
            }

            if (!string.IsNullOrEmpty(movieYear))
            {
                // convert movieYear string to an int
                if (int.TryParse(movieYear, out int yearAsInt))
                {
                    // use '>=' to display all films released that year or newer
                    movies = movies.Where(x => x.ReleaseDate.Year >= yearAsInt);
                }
            }
            /* ======================FILTER SEARCH LOGIC====================== */

            var movieGenreVM = new MovieGenreViewModel
            {
                // the Distinct method prevents duplicate genres
                Genres = new SelectList(await genreQuery.Distinct().ToListAsync()),
                Movies = await movies.ToListAsync(),
                MovieYear = movieYear
            };

            return View(movieGenreVM);
        }

        /* There's no [HttpPost] overload of the Index method because it's not needed. The method 
           isn't changing the state of the app, just filtering data.
           The following overload can be included but isn't necessary.
        */
        [HttpPost]
        public string Index(string searchString, bool notUsed)
        {
            return "From [HttpPost]Index: filter on " + searchString;
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            // displays the intial Create form
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,Genre,Price,Rating,Year")] Movie movie)
        {
            // checks whether the movie entry has any validation errors
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // handles the form post
            return View(movie);
        }

        // GET: Movies/Edit/5
        // could include the [HttpGet] attribute here but it's already the default
        /* Takes the movie ID parameter, looks up movie using the EF FindAsync method, 
           returns the selected movie to the Edit view.
           If a movie cannot be found, NotFound (HTTP 404) is returned. 
        */
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]      // this attribute specifies this Edit method can be invoked only for POST requests
        [ValidateAntiForgeryToken]      // validates the hidden XSRF token generated by antiforgery token generator in the Form Tag Helper in Edit.cshtml
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ReleaseDate,Genre,Price,Rating,Year")] Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            // if the data is valid, it's saved
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    // updated/edited movie data is saved to the db with SaveChangesAsync()
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // after a save, redirect user to the movie list including changes just made
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        /* The ActionName attribute performs mapping for a routing system.
           ASP.NET maps segments of a URL to action methods by name. If a 
           method is renamed, routing normally wouldn't be able to find 
           that method.
           The web app needs two delete methods to cover bases, but they
           need to be named differently for security.
           Using ActionName("Delete") creates the route logic while keeping
           it secure.
        */
        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
            {
                _context.Movie.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
