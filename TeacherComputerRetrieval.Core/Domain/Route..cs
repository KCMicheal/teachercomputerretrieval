using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
