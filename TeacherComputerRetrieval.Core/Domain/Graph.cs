using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherComputerRetrieval.Core.Domain;

public class Graph
{
    private readonly Dictionary<string, List<Route>> _adjacency = new();

    public void AddRoute(Route route)
    {
        if (!_adjacency.ContainsKey(route.Start))
        {
            _adjacency[route.Start] = new List<Route>();
        }

        _adjacency[route.Start].Add(route);
    }

    public IEnumerable<Route> GetRoutesFrom(string node)
    {
        if (_adjacency.ContainsKey(node))
        {
            return _adjacency[node];
        }

        return Enumerable.Empty<Route>();
    }
}
