using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CombinatorialOptimizer
{
    public static class TspSolver
    {
        public static SolverResult SolveBranchAndBound(int[][] matrix, int startVertex = 0)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            bool[] visited = new bool[n];
            int[] currentPath = new int[n + 1];
            int[] bestPath = new int[n + 1];
            double bestCost = double.PositiveInfinity;

            visited[startVertex] = true;
            currentPath[0] = startVertex;

            void Backtrack(int level, double currentCost)
            {
                if (level == n)
                {
                    int lastVertex = currentPath[level - 1];
                    int returnEdge = matrix[lastVertex][startVertex];
                    if (returnEdge > 0 && currentCost + returnEdge < bestCost)
                    {
                        bestCost = currentCost + returnEdge;
                        Array.Copy(currentPath, bestPath, n);
                        bestPath[n] = startVertex;
                    }
                    return;
                }

                int curr = currentPath[level - 1];
                for (int next = 0; next < n; next++)
                {
                    if (!visited[next] && matrix[curr][next] > 0)
                    {
                        double nextCost = currentCost + matrix[curr][next];
                        if (nextCost < bestCost)
                        {
                            visited[next] = true;
                            currentPath[level] = next;
                            Backtrack(level + 1, nextCost);
                            visited[next] = false;
                        }
                    }
                }
            }

            Backtrack(1, 0);
            sw.Stop();

            if (double.IsPositiveInfinity(bestCost))
            {
                return new SolverResult(false, -1, "Гамильтонов цикл не найден", sw.Elapsed.TotalMilliseconds);
            }

            return new SolverResult(true, bestCost, string.Join(" -> ", bestPath), sw.Elapsed.TotalMilliseconds);
        }

        public static SolverResult SolveNearestNeighbor2Opt(int[][] matrix, int startVertex = 0)
        {
            var sw = Stopwatch.StartNew();
            int n = matrix.Length;
            bool[] visited = new bool[n];
            var tour = new List<int> { startVertex };
            visited[startVertex] = true;

            int curr = startVertex;
            for (int step = 1; step < n; step++)
            {
                int nextBest = -1;
                int minEdge = int.MaxValue;
                for (int candidate = 0; candidate < n; candidate++)
                {
                    if (!visited[candidate] && matrix[curr][candidate] > 0 && matrix[curr][candidate] < minEdge)
                    {
                        minEdge = matrix[curr][candidate];
                        nextBest = candidate;
                    }
                }

                if (nextBest == -1)
                {
                    sw.Stop();
                    return new SolverResult(false, -1, "Не удалось построить маршрут", sw.Elapsed.TotalMilliseconds);
                }

                visited[nextBest] = true;
                tour.Add(nextBest);
                curr = nextBest;
            }

            if (matrix[curr][startVertex] <= 0)
            {
                sw.Stop();
                return new SolverResult(false, -1, "Нет замыкающего ребра в начальную вершину", sw.Elapsed.TotalMilliseconds);
            }

            bool improved = true;
            while (improved)
            {
                improved = false;
                for (int i = 1; i < n - 1; i++)
                {
                    for (int k = i + 1; k < n; k++)
                    {
                        double currentCost = CalculateTourCost(tour, matrix);
                        var newTour = new List<int>(tour);
                        newTour.Reverse(i, k - i + 1);
                        double newCost = CalculateTourCost(newTour, matrix);
                        if (newCost < currentCost)
                        {
                            tour = newTour;
                            improved = true;
                        }
                    }
                }
            }

            double finalCost = CalculateTourCost(tour, matrix);
            tour.Add(startVertex);
            sw.Stop();

            return new SolverResult(true, finalCost, string.Join(" -> ", tour), sw.Elapsed.TotalMilliseconds);
        }

        private static double CalculateTourCost(List<int> tour, int[][] matrix)
        {
            double sum = 0;
            int n = tour.Count;
            for (int i = 0; i < n; i++)
            {
                int u = tour[i];
                int v = tour[(i + 1) % n];
                int w = matrix[u][v];
                if (w <= 0) return double.PositiveInfinity;
                sum += w;
            }
            return sum;
        }
    }
}
