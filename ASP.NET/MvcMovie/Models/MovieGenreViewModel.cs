using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace MvcMovie.Models;

public class MovieGenreViewModel
{
    public List<Movie>? Movies { get; set; }    // list of movies
    public SelectList? Genres { get; set; }     // list of genres
    public string? MovieGenre { get; set; }     // filter by genre
    public string? MovieYear { get; set; }      // filter by year
    public string? SearchString { get; set; }    // user's text in search text box. Can do partial title
}