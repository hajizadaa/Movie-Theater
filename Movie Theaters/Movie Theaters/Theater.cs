using System.ComponentModel.Design;

namespace Movie_Theaters;

public class Theater : Base
{
    private Movie[] _movies = new Movie[0];
    
    public Theater(string name)
    {
        Name = name;
        Id++;
    }
    
    public void AddMovie(Movie movie)
    {
        bool isThere = false;
        if (_movies.Length != 0)
        {
            for (int i = 0; i < _movies.Length; i++) 
                if (_movies[i] == movie)
                {
                    isThere = true;
                    break;
                }
        }

        if (isThere == false)
        {
            Array.Resize(ref _movies, _movies.Length + 1);
            _movies[_movies.Length - 1] = movie;
            Console.WriteLine("Movie added successfuly\n(Press any key to continue)");
            Console.ReadKey();
            Console.Clear();
        }
        else
        {
            Console.WriteLine("Movie already exists in theater\n(Press any key to continue)");
            Console.ReadKey();
            Console.Clear();
        }
    }

    public void ListAllMovies()
    {
        Console.WriteLine("Movie List:");
        for (int i = 0; i < _movies.Length; i++)
        {
            Console.WriteLine($"{i+1}.{_movies[i].GetName()}");
        }
    }

    public void RemoveMovie(int location)
    {
        int movieLocation = location;
        Movie temp;
        for (int i = movieLocation; i < _movies.Length - 1; i++)
        {
            temp = _movies[i];
            _movies[i] = _movies[i + 1];
            _movies[i] = temp;
        }
        Array.Resize(ref _movies, _movies.Length - 1);
    }
}