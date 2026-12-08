namespace MovieCore.Entities;
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? Year { get; set; }      
    public int Duration { get; set; } // minuter
    public int? DirectorId { get; set; }
    public Director? Director { get; set; }
    public int? CountryId { get; set; }
    public Country? Country { get; set; }
    public int GenreId { get; set; } // FK
    public Genre Genre { get; set; } = null!; // navigation
    public MovieDetails? MovieDetails { get; set; } // navigation
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<MovieActor> MovieActors { get; set; } = [];
}