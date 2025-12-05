const uint date = 1;

Year yr = new Year(2025);
IDay? day = yr.GetDay(date);
if (day == null)
{
    Console.WriteLine($"Could not find day: {yr.year}_{date}");
    return;
}

string? input = yr.GetIO.GetInput(yr.year, day.GetDay());
if (input == null)
{
    Console.WriteLine($"Could not get input for: {yr.year}_{date}");
    return;
}

day.ResetState();
day.LoadInput(input);
Console.WriteLine($"{yr.year}_{day.GetDay()}: Part 1: {day.Part1()}, Part 2: {day.Part2()}");