using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CombinatorialOptimizer
{
    public static class ShortestPathSolver
    {
        public static SolverResult SolveDijkstra(int[][] matrix, int start, int end)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            double[] dist = Enumerable.Repeat(double.PositiveInfinity, n).ToArray();
            int[] parent = Enumerable.Repeat(-1, n).ToArray();
            bool[] visited = new bool[n];

            dist[start] = 0;

            for (int count = 0; count < n - 1; count++)
            {
                int u = -1;
                double minVal = double.PositiveInfinity;
                for (int v = 0; v < n; v++)
                {
                    if (!visited[v] && dist[v] < minVal)
                    {
                        minVal = dist[v];
                        u = v;
                    }
                }

                if (u == -1) break;
                visited[u] = true;

                for (int v = 0; v < n; v++)
                {
                    if (!visited[v] && matrix[u][v] > 0 && dist[u] + matrix[u][v] < dist[v])
                    {
                        dist[v] = dist[u] + matrix[u][v];
                        parent[v] = u;
                    }
                }
            }

            sw.Stop();
            if (double.IsPositiveInfinity(dist[end]))
            {
                return new SolverResult(false, -1, "Путь не существует", sw.Elapsed.TotalMilliseconds);
            }

            string path = ReconstructPath(parent, start, end);
            return new SolverResult(true, dist[end], path, sw.Elapsed.TotalMilliseconds);
        }

        public static SolverResult SolveBellmanFord(int[][] matrix, int start, int end)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            double[] dist = Enumerable.Repeat(double.PositiveInfinity, n).ToArray();
            int[] parent = Enumerable.Repeat(-1, n).ToArray();
            dist[start] = 0;

            var edges = new List<(int U, int V, int W)>();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i != j && matrix[i][j] != 0)
                    {
                        edges.Add((i, j, matrix[i][j]));
                    }
                }
            }

            for (int iter = 1; iter < n; iter++)
            {
                bool changed = false;
                foreach (var edge in edges)
                {
                    if (!double.IsPositiveInfinity(dist[edge.U]) && dist[edge.U] + edge.W < dist[edge.V])
                    {
                        dist[edge.V] = dist[edge.U] + edge.W;
                        parent[edge.V] = edge.U;
                        changed = true;
                    }
                }
                if (!changed) break;
            }

            sw.Stop();
            if (double.IsPositiveInfinity(dist[end]))
            {
                return new SolverResult(false, -1, "Путь не существует", sw.Elapsed.TotalMilliseconds);
            }

            string path = ReconstructPath(parent, start, end);
            return new SolverResult(true, dist[end], path, sw.Elapsed.TotalMilliseconds);
        }

        private static string ReconstructPath(int[] parent, int start, int end)
        {
            var stack = new Stack<int>();
            int curr = end;
            while (curr != -1)
            {
                stack.Push(curr);
                if (curr == start) break;
                curr = parent[curr];
            }
            return string.Join(" -> ", stack);
        }
    }
}
