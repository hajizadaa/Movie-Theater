namespace Movie_Theaters;

public class Movie : Base 
{
    public string Director { get; set; }
    public string Genre { get; set; }
    public int AgeLimit { get; set; }

    public Movie(string name, string director, string genre, int ageLimit)
    {
        Name = name;
        Director = director;
        Genre = genre;
        AgeLimit = ageLimit;
        Id++;
    }
}