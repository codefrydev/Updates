---
title: "Graph and Pathfinding Algorithms"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Shortest paths, graph traversal, minimum spanning trees, connectivity, maximum flow, and matching algorithms."
tags: ["Algorithms", "Graphs", "Pathfinding"]
keywords: ["Dijkstra", "Bellman-Ford", "Floyd-Warshall", "Tarjan", "BFS", "DFS", "Max Flow"]
cover:
    image: "algorithms/covers/graph-and-pathfinding.png"
    alt: "Graph and Pathfinding Algorithms algorithm thumbnail"
---

Graph algorithms model networks, dependencies, routing, and resource allocation.

## Traversal & Pathfinding

{{< algo-sim algo="graph-and-pathfinding" family="graph" gif="../../algorithms/gifs/graph-and-pathfinding.gif" alt="Step-by-step visualization of Graph and Pathfinding Algorithms" >}}

- **Breadth-first search (BFS)**: Level-order traversal; finds shortest paths in unweighted graphs in `O(V + E)`.
- **Depth-first search (DFS)**: Explores as deep as possible before backtracking; underpins cycle detection and topological sorting.
- **Best-first search**: Expands nodes prioritized by a heuristic evaluation function.
- **Bidirectional search**: Searches simultaneously from source and target, meeting in the middle.
- **Lee algorithm**: BFS-based grid maze router used in VLSI and PCB routing.
- **Pathfinding**: Finding optimal routes in graphs, grids, or navigation meshes.
- **Nearest neighbour algorithm**: Greedy TSP heuristic visiting the closest unvisited node.

## Shortest Path Algorithms

Solving the **Shortest path problem**:

- **Dijkstra's algorithm**: Single-source shortest paths for non-negative edge weights (`O((V + E) log V)` with a binary heap).
- **Bellman–Ford algorithm**: Handles negative edge weights and detects negative cycles in `O(VE)`.
- **Floyd–Warshall algorithm**: All-pairs shortest paths via dynamic programming in `O(V³)`.
- **Johnson's algorithm**: All-pairs shortest paths for sparse graphs by reweighting edges with Bellman–Ford and running Dijkstra from each vertex.

## Trees, Ordering & Connectivity

- **Prim's algorithm**: Greedy Minimum Spanning Tree (MST) builder growing from an arbitrary start vertex.
- **Topological sorting**: Linear ordering of vertices in a Directed Acyclic Graph (DAG) such that every edge `u → v` places `u` before `v`.
- **Strongly connected component (SCC)**: Maximal subgraph where every vertex is reachable from every other.
  - **Tarjan's strongly connected components algorithm**: Single-pass DFS using low-link values (`O(V + E)`).
  - **Kosaraju's algorithm**: Two-pass DFS using the transpose graph (`O(V + E)`).
- **Biconnected component**: Maximal biconnected subgraph (remains connected after removing any single vertex).
- **Lowest common ancestor (LCA)**: Deepest node that is an ancestor of two given nodes in a tree.
- **Transitive reduction**: Minimal edge set preserving reachability in a DAG.
- **Cuthill–McKee algorithm**: BFS-based permutation reducing sparse matrix bandwidth.

## Network Flow & Matching

Modeling capacity-constrained **Flow networks** and the **Maximum flow problem**:

- **Ford–Fulkerson algorithm**: Augmenting-path method on residual graphs.
- **Edmonds–Karp algorithm**: Ford–Fulkerson using BFS for shortest augmenting paths (`O(VE²)`).
- **Dinic's algorithm**: Level-graph blocking flows (`O(V²E)`, faster on unit networks).
- **Push–relabel maximum flow algorithm**: Maintains preflows and node heights locally.
- **Assignment problem** & **Hungarian algorithm**: Solves minimum-weight bipartite matching in `O(V³)`.
- **Independent set** & **Bron–Kerbosch algorithm**: Finding maximal cliques / independent sets via backtracking.
