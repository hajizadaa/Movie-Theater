using System.Runtime.InteropServices.Marshalling;
using System.Xml.XPath;

namespace Movie_Theaters;

class Program
{
    static bool canInput(ref string name)
    {
        Console.Clear();
        Console.WriteLine("If you want to back main menu type Exit");
        Console.Write($"{name}: ");
        name = Console.ReadLine();
        if (!String.IsNullOrEmpty(name))
        {
            if (name.ToUpper() != "EXIT")
                return true;
            else
            {
                Console.Clear();
                Console.WriteLine("Exited successfuly!\n(Press any key to continue)");
                NextPage();
                return false;
            }
        }
        else
        {
            Console.Clear();
            Console.WriteLine("You must write something!\n(Press any key to continue)");
            NextPage();
            return false;
        }
    }

    static void NextPage()
    {
        Console.ReadKey();
        Console.Clear();
    }
    
    static void Main(string[] args)
    {
        
        Movie[] createdMovies = new Movie[0];
        Genre[] genres = new Genre[0];
        Theater[] theaters = new Theater[0];
        
        bool isRunning = true;
        
        while (isRunning)
        {
            Console.WriteLine("Menu");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("1.Create Theater\n" + "2.Create Genre\n" + "3.Create Movie\n" + "4.Enter Theater\n" + "5.Exit");
            
            Console.Write("Input: "); 
            int choice; 
            bool isParsed = int.TryParse(Console.ReadLine(), out choice);
            
            if (isParsed)
            {
                Console.Clear();
                switch (choice)
                {
                    case 1:
                        string name = "Theater";
                        if (canInput(ref name))
                        {
                            Theater t = new Theater(name);
                            Array.Resize(ref theaters, theaters.Length + 1);
                            theaters[theaters.Length - 1] = t;
                            Console.WriteLine("Theater created successfuly!\n(Press any key to continue)");
                            NextPage();
                        }
                        break;
                    case 2:
                        name = "Genre";
                        if (canInput(ref name))
                        {
                            Genre g = new Genre(name);
                            Array.Resize(ref genres, genres.Length + 1);
                            genres[genres.Length - 1] = g;
                            Console.WriteLine("Genre created successfuly!\n(Press any key to continue)");
                            NextPage();
                        }
                        
                        break;
                    case 3:
                        name = "Movie";
                        string directorName = "Director";
                        if (canInput(ref name))
                        {
                            if (canInput(ref directorName))
                            {
                                Console.Clear();
                                Console.WriteLine("Choose Genre");
                                for (int i = 0; i < genres.Length; i++)
                                    Console.WriteLine($"{i+1}.{genres[i].GetName()}");

                                Console.Write("Input: ");
                                isParsed = int.TryParse(Console.ReadLine(), out choice);
                                if (isParsed == true)
                                {
                                    choice -= 1;
                                    string genreName = "";
                                    
                                    if (choice < genres.Length)
                                        genreName = genres[choice].GetName();
                                    else
                                    {
                                        Console.WriteLine("There is no such an option\n(Press any key to continue)");
                                        NextPage();
                                    }

                                    if (!String.IsNullOrEmpty(genreName))
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Age:\n" + "1.+13\n" + "2.+16\n" + "3.+18");
                                        Console.Write("Input: ");
                                        
                                        int input;
                                        int ageLimit = 0;
                                        
                                        isParsed = int.TryParse(Console.ReadLine(), out input);
                                        if (isParsed == true)
                                        {
                                            switch (input)
                                            {
                                                case 1:
                                                    ageLimit = 13;
                                                    break;
                                                case 2:
                                                    ageLimit = 16;
                                                    break;
                                                case 3:
                                                    ageLimit = 18;
                                                    break;
                                                default:
                                                    Console.WriteLine("There is no such an option\n(Press any key to continue)");
                                                    NextPage();
                                                    break;
                                            }
                                            
                                            //CREATING MOVIE
                                            Console.Clear();
                                            Movie m = new(name, directorName, genreName, ageLimit);
                                            Array.Resize(ref createdMovies, createdMovies.Length + 1);
                                            createdMovies[createdMovies.Length - 1] = m;
                                            Console.WriteLine("Movie created successfuly!\n(Press any key to continue)");
                                            NextPage();
                                        }
                                        else
                                        {
                                            Console.WriteLine("You must type integer\n(Press any key to continue)");
                                            NextPage();
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("You must type integer\n(Press any key to continue)");
                                    NextPage();
                                    break;
                                }
                            }
                        }
                        break;
                    case 4:
                        if (theaters.Length == 0)
                        {
                            Console.WriteLine("There is no theater\n(Press any key to continue)");
                            NextPage();
                            break;
                        }
                        Console.WriteLine("Theaters: ");
                        for (int i = 0; i < theaters.Length; i++)
                            Console.WriteLine($"{i+1}.{theaters[i].GetName()}");
                        
                        Console.Write("Input: ");
                        int theaterChoice;
                        isParsed = int.TryParse(
                            Console.ReadLine(), out theaterChoice);
                        theaterChoice--;
                        
                        if (isParsed == true)
                        {
                            bool isCinemaRunning = true;
                            while (isCinemaRunning)
                            {
                                
                                Console.Clear();
                                Console.WriteLine("Menu:");
                                Console.WriteLine("1.Add Movie\n" + "2.Show Movies\n" + "3.Delete Movie\n" + "4.Exit Cinema");
                                Console.Write("Input: ");
                                int c;
                                isParsed = int.TryParse(Console.ReadLine(), out c);
                                if (isParsed == true)
                                {
                                    switch (c)
                                    {
                                        case 1:
                                            Console.Clear();
                                            Console.WriteLine("Movies: ");
                                            for (int i = 0; i < createdMovies.Length; i++)
                                                Console.WriteLine($"{i+1}.{createdMovies[i].GetName()}");
                                            Console.Write("Input: ");
                                            int movieChoice;
                                            isParsed = int.TryParse(Console.ReadLine(), out movieChoice);
                                            if (isParsed == false)
                                            {
                                                Console.WriteLine("You must input integer.\n(Press any key to continue)");
                                                NextPage();
                                                break;
                                            }
                                            movieChoice--;
                                            theaters[theaterChoice].AddMovie(createdMovies[movieChoice]);
                                            break;
                                        case 2:
                                            Console.Clear();
                                            theaters[theaterChoice].ListAllMovies();
                                            Console.WriteLine("(Press any key to continue)");
                                            NextPage();
                                            break;
                                        case 3:
                                            Console.Clear();
                                            theaters[theaterChoice].ListAllMovies();
                                            Console.Write("Input: ");
                                            int toBeDeleted;
                                            isParsed = int.TryParse(Console.ReadLine(), out toBeDeleted);
                                            if (isParsed == false)
                                            {
                                                Console.WriteLine("You must input integer.\n(Press any key to continue)");
                                                NextPage();
                                                break;
                                            }
                                            theaters[theaterChoice].RemoveMovie(toBeDeleted);
                                            Console.WriteLine("Movie deleted successfuly!");
                                            NextPage();
                                            break;
                                        case 4:
                                            isCinemaRunning = false;
                                            Console.Clear();
                                            break;
                                        default:
                                            Console.WriteLine("There is no such an option\n(Press any key to continue)");
                                            NextPage();
                                            break;
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("You must type integer\n(Press any key to continue)");
                                    NextPage();
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("You must type integer");
                            NextPage();
                            break;
                        }
                        
                        break;
                    case 5:
                        isRunning = false;
                        Console.Clear();
                        Console.WriteLine("Exited Successfuly!");
                        break;
                    default:
                        Console.WriteLine("There is no such an option.\n(Press any key to continue)");
                        NextPage();
                        break;
                }
            }
            else
            {
                Console.WriteLine("You must write integer\n(Press any key to continue)");
                NextPage();
            }
        }
    }
}