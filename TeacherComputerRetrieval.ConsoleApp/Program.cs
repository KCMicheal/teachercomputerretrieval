using TeacherComputerRetrieval.Core.Domain;
using TeacherComputerRetrieval.Core.Parsing;
using TeacherComputerRetrieval.Core.Services.Implementations;

var input = args.Length > 0
    ? args[0]
    : "AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7";

var routes = InputParser.Parse(input);

var graph = new Graph();

foreach (var r in routes)
    graph.AddRoute(r);

var service = new RouteService(graph);

Console.WriteLine($"Output #1: {service.GetRouteDistance("A-B-C")}");
Console.WriteLine($"Output #2: {service.GetRouteDistance("A-E-B-C-D")}");
Console.WriteLine($"Output #3: {service.GetRouteDistance("A-E-D")}");
Console.WriteLine($"Output #4: {service.CountTripsWithMaxStops("C", "C", 3)}");
Console.WriteLine($"Output #5: {service.CountTripsWithExactStops("A", "C", 4)}");
Console.WriteLine($"Output #6: {service.GetShortestDistance("A", "C")}");
Console.WriteLine($"Output #7: {service.GetShortestCycle("B")}");
Console.WriteLine($"Output #8: {service.CountRoutesWithMaxDistance("C", "C", 30)}");