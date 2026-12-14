using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CombinatorialOptimizer
{
    public static class MstSolver
    {
        public static SolverResult SolvePrim(int[][] matrix)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            int[] parent = Enumerable.Repeat(-1, n).ToArray();
            double[] key = Enumerable.Repeat(double.PositiveInfinity, n).ToArray();
            bool[] inMst = new bool[n];

            key[0] = 0;

            for (int count = 0; count < n; count++)
            {
                int u = -1;
                double minKey = double.PositiveInfinity;
                for (int v = 0; v < n; v++)
                {
                    if (!inMst[v] && key[v] < minKey)
                    {
                        minKey = key[v];
                        u = v;
                    }
                }

                if (u == -1)
                {
                    sw.Stop();
                    return new SolverResult(false, -1, "Граф несвязный", sw.Elapsed.TotalMilliseconds);
                }

                inMst[u] = true;

                for (int v = 0; v < n; v++)
                {
                    if (matrix[u][v] > 0 && !inMst[v] && matrix[u][v] < key[v])
                    {
                        parent[v] = u;
                        key[v] = matrix[u][v];
                    }
                }
            }

            double totalWeight = 0;
            var edgesStr = new List<string>();
            for (int i = 1; i < n; i++)
            {
                int u = Math.Min(parent[i], i);
                int v = Math.Max(parent[i], i);
                int w = matrix[i][parent[i]];
                totalWeight += w;
                edgesStr.Add(string.Format("({0}-{1}:{2})", u, v, w));
            }
            edgesStr.Sort();

            sw.Stop();
            return new SolverResult(true, totalWeight, string.Join(", ", edgesStr), sw.Elapsed.TotalMilliseconds);
        }

        public static SolverResult SolveKruskal(int[][] matrix)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            var edges = new List<(int U, int V, int W)>();

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (matrix[i][j] > 0)
                    {
                        edges.Add((i, j, matrix[i][j]));
                    }
                }
            }

            edges.Sort((a, b) => a.W.CompareTo(b.W));

            int[] dsuParent = Enumerable.Range(0, n).ToArray();
            int Find(int x) => dsuParent[x] == x ? x : (dsuParent[x] = Find(dsuParent[x]));

            double totalWeight = 0;
            var selectedEdges = new List<string>();
            int edgesCount = 0;

            foreach (var edge in edges)
            {
                int rootU = Find(edge.U);
                int rootV = Find(edge.V);
                if (rootU != rootV)
                {
                    dsuParent[rootU] = rootV;
                    totalWeight += edge.W;
                    selectedEdges.Add(string.Format("({0}-{1}:{2})", edge.U, edge.V, edge.W));
                    edgesCount++;
                    if (edgesCount == n - 1) break;
                }
            }

            sw.Stop();
            if (edgesCount != n - 1)
            {
                return new SolverResult(false, -1, "Граф несвязный", sw.Elapsed.TotalMilliseconds);
            }

            selectedEdges.Sort();
            return new SolverResult(true, totalWeight, string.Join(", ", selectedEdges), sw.Elapsed.TotalMilliseconds);
        }
    }
}
