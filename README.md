---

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

**TeacherComputerRetrieval.Core**

Contains the core domain logic of the application:

* Graph representation
* Routing algorithms
* Domain models

**TeacherComputerRetrieval.ConsoleApp**

Acts as the program entry point:

* Builds the route graph from input data
* Executes the required queries
* Displays the resulting outputs

**TeacherComputerRetrieval.Tests**

Contains **NUnit unit tests** that validate the correctness of the routing algorithms and ensure the solution behaves as expected.

---

# Core Design

The routing system is implemented using a **Directed Weighted Graph** backed by an adjacency list.

Each academy represents a node in the graph, and each route represents a directed edge containing a distance value.

Example representation:

A → B (5)
B → C (4)
C → D (8)

This structure allows efficient traversal when calculating routes, distances, and path constraints.

---

# Algorithms Used

| Problem Requirement             | Implementation Approach  |
| ------------------------------- | ------------------------ |
| Route distance                  | Sequential edge lookup   |
| Trips with maximum stops        | Depth-First Search (DFS) |
| Trips with exact stops          | Depth-First Search (DFS) |
| Shortest route                  | Dijkstra’s Algorithm     |
| Routes with distance constraint | DFS with pruning         |

DFS was chosen for route enumeration problems due to its natural fit for exploring multiple possible paths within constraints.

Dijkstra’s Algorithm was used to determine the shortest distance between academies because the graph uses positive edge weights.

---

# Assumptions

The following assumptions were made based on the problem description:

* Routes are **directed**.
* A route will not appear more than once in the input.
* The starting and ending academies for a route definition are always different.
* All distances are positive integers.

---

# Running the Application

### Build the solution

```
dotnet build
```

### Run the console application

```
dotnet run --project TeacherComputerRetrieval.ConsoleApp
```

### Run the unit tests

```
dotnet test
```

---

# Example Input

```
AB5, BC4, CD8, DC8, DE6, AD5, CE2, EB3, AE7
```

---

# Expected Output

```
9
22
NO SUCH ROUTE
2
3
9
9
7
```

These outputs correspond directly to the questions defined in the challenge specification.

---