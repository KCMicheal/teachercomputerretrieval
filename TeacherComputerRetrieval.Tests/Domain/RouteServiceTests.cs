using TeacherComputerRetrieval.Core.Domain;
using TeacherComputerRetrieval.Core.Parsing;
using TeacherComputerRetrieval.Core.Services.Implementations;

namespace TeacherComputerRetrieval.Tests.Domain
{
    public class RouteServiceTests
    {
        private RouteService _service;

        [SetUp]
        public void Setup()
        {
            var input = "AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7";
            var routes = InputParser.Parse(input);
            var graph = new Graph();
            foreach (var r in routes)
                graph.AddRoute(r);
            _service = new RouteService(graph);
        }

        [Test]
        public void Distance_A_B_C_Should_Be_9()
        {
            var result = _service.GetRouteDistance("A-B-C");

            Assert.That(result, Is.EqualTo("9"));
        }

        [Test]
        public void Distance_A_E_D_Should_Return_NoRoute()
        {
            var result = _service.GetRouteDistance("A-E-D");

            Assert.That(result, Is.EqualTo("NO SUCH ROUTE"));
        }

        [Test]
        public void Trips_C_To_C_Max3Stops_Should_Be_2()
        {
            var result = _service.CountTripsWithMaxStops("C", "C", 3);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void Trips_A_To_C_Exactly4Stops_Should_Be_3()
        {
            var result = _service.CountTripsWithExactStops("A", "C", 4);

            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void Shortest_A_To_C_Should_Be_9()
        {
            var result = _service.GetShortestDistance("A", "C");

            Assert.That(result, Is.EqualTo(9));
        }

        [Test]
        public void Shortest_B_To_B_Should_Be_9()
        {
            var result = _service.GetShortestCycle("B");

            Assert.That(result, Is.EqualTo(9));
        }

        [Test]
        public void Routes_C_To_C_DistanceLessThan30_Should_Be_7()
        {
            var result = _service.CountRoutesWithMaxDistance("C", "C", 30);

            Assert.That(result, Is.EqualTo(7));
        }
    }
}
