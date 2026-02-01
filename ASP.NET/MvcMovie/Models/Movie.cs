using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class Movie
{
    /* VALIDATION ATTRIBUTES
       Required and MinimumLength
       - Indicate that a property must have a value but the user could 
         enter white space to satisfy this validation

       RegularExpression
       - Used to limit what characters can be input
       -- In "Genre": Must only use letters. The first letter is required to be 
          uppercase. White spaces are allowed while numbers, and special characters 
          are not allowed.
       -- In "Rating": Requires that the first character be an uppercase letter.
          Allows special characters and numbers in subsequent spaces. "PG-13" is 
          valid for a rating, but fails for a "Genre".
        
        Range
        - Contains a value to within a specified range.

        StringLength
        - Sets the maximum length of a string property, and optionally a minimum length.
     */
    public int Id { get; set; }                 // required by the database for the primary key

    [StringLength(60, MinimumLength = 3)]
    [Required]
    public string? Title { get; set; }          // name of the movie

    // DataType.Date does not provide any validation
    [Display(Name = "Release Date")]
    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    [Range(1, 100)]
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18, 2)")]       // required for EF Core to correctly map Price to currency in the db
    public decimal Price { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]
    [Required]
    [StringLength(30)]
    public string? Genre { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z0-9""'\s-]*$")]
    [StringLength(5)]
    [Required]
    public string? Rating { get; set; }
}