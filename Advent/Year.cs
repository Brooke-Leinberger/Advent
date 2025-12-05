using System.Reflection;

public class Year
{
    public readonly uint year;
    private AdventIO io;

    public Year(uint year)
    {
        this.year = year;
        io = new AdventIO(year);
    }
    public AdventIO GetIO {get => io;}
    public IDay? GetDay(uint index)
    {
        string name = String.Format("Day_{0}_{1:00}", year, index);
        // Console.WriteLine("Searching for class: {0}", name);

        // Get the type contained in the name string
        Type? type = Type.GetType(name, false);
        if (type == null) return null;

        // create an instance of that type
        object? instance = Activator.CreateInstance(type);
        if (instance == null) return null;

        return instance as IDay;
    }
}