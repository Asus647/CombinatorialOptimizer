
using System;

namespace CombinatorialOptimizer
{
    public static class UnitTests
    {
        private static int _passed;
        private static int _failed;

        public static int RunAll()
        {
            _passed = 0;
            _failed = 0;

            Console.WriteLine("=== МОДУЛЬНОЕ ТЕСТИРОВАНИЕ ===");

            Test("Дейкстра", TestDijkstra);
            Test("Беллман-Форд", TestBellmanFord);
            Test("Прим", TestPrim);
            Test("Краскал", TestKruskal);
            Test("TSP: ветви и границы", TestTspBranchAndBound);
            Test("TSP: ближайший сосед + 2-opt", TestTspNearestNeighbor);
            Test("Обработка несвязного графа", TestDisconnectedGraph);
            Test("Сериализация матрицы", TestMatrixSerializer);

            Console.WriteLine();
            Console.WriteLine("Успешно: " + _passed);
            Console.WriteLine("Ошибок: " + _failed);
            Console.WriteLine("==============================");
            return _failed;
        }

        private static void Test(string name, Action action)
        {
            try
            {
                action();
                _passed++;
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name + ": " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }

        private static void AssertValue(double actual, double expected)
        {
            Assert(Math.Abs(actual - expected) < 0.0001,
                "Ожидалось " + expected + ", получено " + actual);
        }

        private static int[][] CreateGraph()
        {
            return new int[][]
            {
                new int[] { 0, 4, 2, 0 },
                new int[] { 4, 0, 1, 5 },
                new int[] { 2, 1, 0, 8 },
                new int[] { 0, 5, 8, 0 }
            };
        }

        private static void TestDijkstra()
        {
            SolverResult result =
                ShortestPathSolver.SolveDijkstra(CreateGraph(), 0, 3);

            Assert(result.IsSuccess, "Путь не найден.");
            AssertValue(result.OptimalValue, 8);
        }

        private static void TestBellmanFord()
        {
            SolverResult result =
                ShortestPathSolver.SolveBellmanFord(CreateGraph(), 0, 3);

            Assert(result.IsSuccess, "Путь не найден.");
            AssertValue(result.OptimalValue, 8);
        }

        private static void TestPrim()
        {
            SolverResult result = MstSolver.SolvePrim(CreateGraph());

            Assert(result.IsSuccess, "Остовное дерево не построено.");
            AssertValue(result.OptimalValue, 8);
        }

        private static void TestKruskal()
        {
            SolverResult result = MstSolver.SolveKruskal(CreateGraph());

            Assert(result.IsSuccess, "Остовное дерево не построено.");
            AssertValue(result.OptimalValue, 8);
        }

        private static void TestTspBranchAndBound()
        {
            int[][] matrix = new int[][]
            {
                new int[] { 0, 10, 15, 20 },
                new int[] { 10, 0, 35, 25 },
                new int[] { 15, 35, 0, 30 },
                new int[] { 20, 25, 30, 0 }
            };

            SolverResult result =
                TspSolver.SolveBranchAndBound(matrix);

            Assert(result.IsSuccess, "Маршрут не найден.");
            AssertValue(result.OptimalValue, 80);
        }

        private static void TestTspNearestNeighbor()
        {
            int[][] matrix = new int[][]
            {
                new int[] { 0, 10, 15, 20 },
                new int[] { 10, 0, 35, 25 },
                new int[] { 15, 35, 0, 30 },
                new int[] { 20, 25, 30, 0 }
            };

            SolverResult result =
                TspSolver.SolveNearestNeighbor2Opt(matrix);

            Assert(result.IsSuccess, "Маршрут не найден.");
            AssertValue(result.OptimalValue, 80);
        }

        private static void TestDisconnectedGraph()
        {
            int[][] matrix = new int[][]
            {
                new int[] { 0, 2, 0 },
                new int[] { 2, 0, 0 },
                new int[] { 0, 0, 0 }
            };

            SolverResult prim = MstSolver.SolvePrim(matrix);
            SolverResult kruskal = MstSolver.SolveKruskal(matrix);

            Assert(!prim.IsSuccess, "Прим должен обнаружить несвязный граф.");
            Assert(!kruskal.IsSuccess, "Краскал должен обнаружить несвязный граф.");
        }

        private static void TestMatrixSerializer()
        {
            int[][] original = CreateGraph();

            string json = MatrixSerializer.Serialize(original);
            int[][] restored = MatrixSerializer.Deserialize(json);

            Assert(restored.Length == original.Length,
                "Неверное количество строк.");

            for (int i = 0; i < original.Length; i++)
            {
                Assert(restored[i].Length == original[i].Length,
                    "Неверное количество элементов.");

                for (int j = 0; j < original[i].Length; j++)
                {
                    Assert(restored[i][j] == original[i][j],
                        "Матрицы отличаются.");
                }
            }
        }
    }
}
