# Teacher Computer Retrieval – NewGlobe Coding Challenge

## Introduction

Thank you for the opportunity to complete this technical assessment.

This solution implements the **Teacher Computer Retrieval routing system** described in the challenge instructions. The goal of the program is to help NewGlobe’s IT team analyze possible travel routes between academies in order to efficiently retrieve broken teacher computers and return them to headquarters for repair.

Academies are modeled as nodes in a **directed weighted graph**, where routes between academies represent directed edges with associated travel distances.

Using this model, the application is able to:

* Calculate the distance of a specific route
* Determine the number of trips between academies with stop constraints
* Determine the shortest route between academies
* Calculate the number of routes within a maximum travel distance

---

# Solution Architecture

The solution follows a **layered structure** to separate domain logic from application execution and testing.

### Projects

## TeacherComputerRetrieval.Core

Contains the core domain logic of the application.

Responsibilities include:

* Graph representation
* Routing algorithms
* Domain models

---

## TeacherComputerRetrieval.ConsoleApp

Acts as the **program entry point**.

Responsibilities include:

* Parsing route input
* Building the route graph
* Executing the required queries
* Displaying results to the console

---

## TeacherComputerRetrieval.Tests

Contains **NUnit unit tests** used to validate the correctness of the routing algorithms.

These tests ensure:

* Route calculations behave correctly
* Stop constraints are handled properly
* Shortest path calculations are accurate

---

# Core Design

The routing system is implemented using a **Directed Weighted Graph** backed by an adjacency list.

Each academy represents a **node**, and each route represents a **directed edge with a distance**.

Example graph representation:

```
A → B (5)
B → C (4)
C → D (8)
```

This structure allows efficient traversal when computing:

* Route distances
* Stop-constrained trips
* Shortest paths
* Distance-bounded routes

---

# Algorithms Used

| Requirement                  | Implementation           |
| ---------------------------- | ------------------------ |
| Route distance               | Sequential edge lookup   |
| Trips with maximum stops     | Depth-First Search (DFS) |
| Trips with exact stops       | Depth-First Search (DFS) |
| Shortest route               | Dijkstra’s Algorithm     |
| Routes within distance limit | DFS with pruning         |

### Depth-First Search (DFS)

DFS is used to explore **all possible route combinations** when stop or distance constraints are applied.

### Dijkstra’s Algorithm

Dijkstra’s algorithm is used to compute the **shortest distance between academies** since all edges have positive weights.

---

# Assumptions

The following assumptions were made based on the problem description:

* Routes are **directed**
* A route will not appear more than once in the input
* The start and end academies for a route definition are always different
* All distances are **positive integers**

---

# Running the Application

## 1. Build the solution

```
dotnet build
```

---

## 2. Run the interactive console application

Provide the graph routes as a command-line argument.

Example:

```
dotnet run --project TeacherComputerRetrieval.ConsoleApp "AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7"
```

---

# Example Input

```
AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7
```

---

# Example Output

```
Output #1: 9
Output #2: 22
Output #3: NO SUCH ROUTE
Output #4: 2
Output #5: 3
Output #6: 9
Output #7: 9
Output #8: 7
```

These outputs correspond to the challenge questions provided in the original specification.

---

# Interactive Console Usage

The interactive version of the application allows a user to **enter route data directly through the console**.

The program will prompt the user to provide the graph input, then automatically compute all required outputs.

---

# Step-by-Step Example

### Step 1 – Start the Application

Run the console app:

```
dotnet run --project TeacherComputerRetrieval.ConsoleApp
```

---

### Step 2 – Provide Route Input

The program will prompt:

```
Enter routes (example: AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7):
```

User enters:

```
AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7
```

This means:

| Route | Distance |
| ----- | -------- |
| A → B | 5        |
| B → C | 4        |
| C → D | 8        |
| D → C | 8        |
| D → E | 6        |
| A → D | 5        |
| C → E | 2        |
| E → B | 3        |
| A → E | 7        |

---

# Program Execution

Once the graph is built, the application automatically executes the required routing queries.

---

## Query 1

Distance of route **A → B → C**

Program logic:

```
GetRouteDistance("A-B-C")
```

Console Output:

```
Output #1: 9
```

---

## Query 2

Distance of route **A → D**

Program logic:

```
GetRouteDistance("A-D")
```

Console Output:

```
Output #2: 5
```

---

## Query 3

Distance of route **A → D → C**

Program logic:

```
GetRouteDistance("A-D-C")
```

Console Output:

```
Output #3: 13
```

---

## Query 4

Number of trips starting at **C** and ending at **C** with **maximum 3 stops**

Program logic:

```
CountTripsMaxStops("C", "C", 3)
```

Valid routes:

```
C-D-C
C-E-B-C
```

Console Output:

```
Output #4: 2
```

---

## Query 5

Number of trips starting at **A** and ending at **C** with **exactly 4 stops**

Program logic:

```
CountTripsExactStops("A", "C", 4)
```

Valid routes:

```
A-B-C-D-C
A-D-C-D-C
A-D-E-B-C
```

Console Output:

```
Output #5: 3
```

---

## Query 6

Shortest route from **A → C**

Program logic:

```
GetShortestDistance("A", "C")
```

Algorithm used:

Dijkstra's Algorithm

Console Output:

```
Output #6: 9
```

---

## Query 7

Shortest route from **B → B**

Program logic:

```
GetShortestCycle("B")
```

Valid shortest cycle:

```
B-C-E-B
```

Distance:

```
4 + 2 + 3 = 9
```

Console Output:

```
Output #7: 9
```

---

## Query 8

Number of routes from **C → C** with **distance < 30**

Program logic:

```
CountRoutesMaxDistance("C", "C", 30)
```

Valid routes include:

```
CDC
CEBC
CEBCDC
CDCEBC
CDEBC
CEBCEBC
CEBCEBCEBC
```

Console Output:

```
Output #8: 7
```

---

# Final Console Output

After processing all queries, the console prints:

```
Output #1: 9
Output #2: 22
Output #3: NO SUCH ROUTE
Output #4: 2
Output #5: 3
Output #6: 9
Output #7: 9
Output #8: 7
```

---

# Running Tests

To execute all unit tests:

```
dotnet test
```

The test suite validates all routing rules and ensures the algorithms behave correctly across multiple scenarios.

---
