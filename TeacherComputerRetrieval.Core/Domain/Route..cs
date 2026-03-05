namespace TeacherComputerRetrieval.Core.Domain;

public class Route
{
    public string Start { get; }
    public string End { get; }
    public int Distance { get; }

    public Route(string start, string end, int distance)
    {
        Start = start;
        End = end;
        Distance = distance;
    }
}
