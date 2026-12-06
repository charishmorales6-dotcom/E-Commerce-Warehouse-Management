``[README.md](https://github.com/user-attachments/files/35937043/README.md)
# E-Commerce Order Fulfillment and Warehouse Logistics Management System

A C# (.NET 8) console application for the Data Structures and Algorithms Major Course Output (MCO).
It models an online shop with one warehouse, using **five custom Abstract Data Types built from scratch**
(no built-in collection classes inside the ADTs).

**Student:** Charish Morales | **Section:** BSIT 2A | **Instructor:** Dion Odessy A. Padua

## Features

| ADT | Used for | Menu |
|---|---|---|
| Stack | Truck loading / unloading and status history | 9, 10 |
| Queue (circular array) | Standard packaging line | 5, 6 |
| Priority Queue (min-heap) | Express / VIP dispatch | 7, 8 |
| Set | Unique SKU registry (Union, Intersection, Difference) | 1, 13 |
| Map (hash table, separate chaining) | Order ID to order lookup | 3, 4, 11, 12 |

Extra menu options: **14** runs 51 built-in boundary tests, **15** runs the performance profiler
(also compares iterative and recursive versions).

## How to run

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. Clone the repository and open the folder in Visual Studio Code.
3. In the terminal:

```
cd ECommerceWarehouseSystem
dotnet build
dotnet run
```

## Project structure

```
ECommerceWarehouseSystem/
  DataStructures/   CustomStack, CustomQueue, CustomPriorityQueue, CustomSet, CustomMap
  Models/           Product, Customer, Order
  Services/         WarehouseService (business rules), OperationResult
  Diagnostics/      SelfTests (menu 14), Profiler (menu 15)
  Program.cs        Console menu only
docs/               Technical report, debugging and testing log, defense slides
```

## Big-O summary

| ADT | Main operations | Time |
|---|---|---|
| Stack, Queue | push/pop, enqueue/dequeue | O(1) (amortized for growth) |
| Priority Queue | insert / extract | O(log n) |
| Set | add / contains / remove | O(n) |
| Map | insert / get / remove | O(1) average, O(n) worst case |

## Documentation

The full analysis, test log and presentation are in the [`docs`](docs) folder.

## File descriptions
