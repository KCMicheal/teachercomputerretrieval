using TeacherComputerRetrieval.Core.Domain;

namespace TeacherComputerRetrieval.Core.Services.Implementations;

public class RouteService
{
    private readonly Graph _graph;

    public RouteService(Graph graph)
    {
        _graph = graph;
    }

    public string GetRouteDistance(string routePath)
    {
        var nodes = routePath.Split('-');
        int total = 0;

        for (int i = 0; i < nodes.Length - 1; i++)
        {
            var route = _graph.GetRoutesFrom(nodes[i])
                .FirstOrDefault(r => r.End == nodes[i + 1]);

            if (route == null)
                return "NO SUCH ROUTE";

            total += route.Distance;
        }

        return total.ToString();
    }

    public int CountTripsWithMaxStops(string start, string end, int maxStops)
        => DFSMaxStops(start, end, 0, maxStops);

    private int DFSMaxStops(string current, string end, int stops, int maxStops)
    {
        int count = 0;

        if (stops > maxStops)
            return 0;

        if (stops > 0 && current == end)
            count++;

        foreach (var route in _graph.GetRoutesFrom(current))
            count += DFSMaxStops(route.End, end, stops + 1, maxStops);

        return count;
    }

    public int CountTripsWithExactStops(string start, string end, int exactStops)
        => DFSExactStops(start, end, 0, exactStops);

    private int DFSExactStops(string current, string end, int stops, int exactStops)
    {
        int count = 0;

        if (stops > exactStops)
            return 0;

        if (stops == exactStops && current == end)
            return 1;

        foreach (var route in _graph.GetRoutesFrom(current))
            count += DFSExactStops(route.End, end, stops + 1, exactStops);

        return count;
    }

    public int GetShortestDistance(string start, string end)
    {
        var distances = new Dictionary<string, int>
        {
            [start] = 0
        };
        var queue = new PriorityQueue<string, int>();

        distances[start] = 0;
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var route in _graph.GetRoutesFrom(current))
            {
                int newDist = distances[current] + route.Distance;

                if (!distances.ContainsKey(route.End) || newDist < distances[route.End])
                {
                    distances[route.End] = newDist;
                    queue.Enqueue(route.End, newDist);
                }
            }
        }

        return distances.ContainsKey(end) ? distances[end] : -1;
    }

    public int GetShortestCycle(string start)
    {
        int shortest = int.MaxValue;

        foreach (var route in _graph.GetRoutesFrom(start))
        {
            int distance = route.Distance + GetShortestDistance(route.End, start);

            if (distance < shortest)
                shortest = distance;
        }

        return shortest;
    }

    private void DFSShortestCycle(string current, string target, int distance, ref int shortest)
    {
        if (distance >= shortest)
            return;

        foreach (var route in _graph.GetRoutesFrom(current))
        {
            int newDistance = distance + route.Distance;

            if (newDistance >= shortest)
                continue;

            if (route.End == target)
                shortest = Math.Min(shortest, newDistance);
            else
                DFSShortestCycle(route.End, target, newDistance, ref shortest);
        }
    }

    public int CountRoutesWithMaxDistance(string start, string end, int maxDistance)
        => DFSMaxDistance(start, end, 0, maxDistance);

    private int DFSMaxDistance(string current, string end, int distance, int maxDistance)
    {
        int count = 0;

        foreach (var route in _graph.GetRoutesFrom(current))
        {
            int newDist = distance + route.Distance;

            if (newDist >= maxDistance)
                continue;

            if (route.End == end)
                count++;

            count += DFSMaxDistance(route.End, end, newDist, maxDistance);
        }

        return count;
    }
}