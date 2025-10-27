namespace Movie_Theaters;

public abstract class Base
{
    protected int Id { get; set; }
    protected string Name { get; set; }

    public string GetName()
    {
        return Name;
    }
}