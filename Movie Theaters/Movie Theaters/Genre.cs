namespace Movie_Theaters;

public class Genre : Base
{
    public Genre(string name)
    {
        Name = name;
        Id++;
    }
}