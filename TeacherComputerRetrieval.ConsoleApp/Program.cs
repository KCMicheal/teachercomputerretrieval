using TeacherComputerRetrieval.Core.Domain;
using TeacherComputerRetrieval.Core.Parsing;
using TeacherComputerRetrieval.Core.Services;
using TeacherComputerRetrieval.Core.Services.Implementations;

Console.WriteLine("Enter route map (example: AB5, BC4, CD8):");

var input = Console.ReadLine();

var routes = InputParser.Parse(input);

var graph = new Graph();

foreach (var r in routes)
    graph.AddRoute(r);

var service = new RouteService(graph);

while (true)
{
    Console.WriteLine("\nChoose operation:");
    Console.WriteLine("1 Distance of route");
    Console.WriteLine("2 Trips with max stops");
    Console.WriteLine("3 Trips with exact stops");
    Console.WriteLine("4 Shortest route");
    Console.WriteLine("5 Routes with distance limit");
    Console.WriteLine("6 Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("Enter route (A-B-C):");
            Console.WriteLine(service.GetRouteDistance(Console.ReadLine()));
            break;

        case "2":
            Console.WriteLine("Start:");
            var s1 = Console.ReadLine();
            Console.WriteLine("End:");
            var e1 = Console.ReadLine();
            Console.WriteLine("Max Stops:");
            var ms = int.Parse(Console.ReadLine());

            Console.WriteLine(service.CountTripsWithMaxStops(s1, e1, ms));
            break;

        case "3":
            Console.WriteLine("Start:");
            var s2 = Console.ReadLine();
            Console.WriteLine("End:");
            var e2 = Console.ReadLine();
            Console.WriteLine("Exact Stops:");
            var es = int.Parse(Console.ReadLine());

            Console.WriteLine(service.CountTripsWithExactStops(s2, e2, es));
            break;

        case "4":
            Console.WriteLine("Start:");
            var s3 = Console.ReadLine();
            Console.WriteLine("End:");
            var e3 = Console.ReadLine();

            Console.WriteLine(service.GetShortestDistance(s3, e3));
            break;

        case "5":
            Console.WriteLine("Start:");
            var s4 = Console.ReadLine();
            Console.WriteLine("End:");
            var e4 = Console.ReadLine();
            Console.WriteLine("Max Distance:");
            var md = int.Parse(Console.ReadLine());

            Console.WriteLine(service.CountRoutesWithMaxDistance(s4, e4, md));
            break;

        case "6":
            return;
    }
}