public interface IDay
{
    public uint GetDay();
    public void LoadInput(string input);
    public void ResetState();
    public bool PassTest();
    public int Part1();
    public int Part2();
}