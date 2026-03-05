using TeacherComputerRetrieval.Core.Domain;

namespace TeacherComputerRetrieval.Core.Parsing;

public class InputParser
{
    public static List<Route> Parse(string input)
    {
        var routes = new List<Route>();

        var parts = input.Split(',', StringSplitOptions.TrimEntries);

        foreach (var part in parts)
        {
            var start = part[0].ToString();
            var end = part[1].ToString();
            var distance = int.Parse(part.Substring(2));

            routes.Add(new Route(start, end, distance));
        }

        return routes;
    }
}