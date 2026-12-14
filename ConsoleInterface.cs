using System;
using System.Linq;

namespace CombinatorialOptimizer
{
    public sealed class ConsoleInterface
    {
        private readonly DatabaseManager _db;

        public ConsoleInterface(DatabaseManager db)
        {
            _db = db;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Решение Комбинаторно-оптимизационных задач");
                Console.WriteLine("1. Просмотр задач и зарегистрированных методов решения в Базе данных");
                Console.WriteLine("2. Решение задач на эталонных примерах из Базы данных (сравнение всех методов)");
                Console.WriteLine("3. Ручной ввод графа и решение выбранным методом");
                Console.WriteLine("4. Просмотр истории вычислений из Базы данных");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт меню: ");

                string input = Console.ReadLine();
                string choice = input != null ? input.Trim() : string.Empty;

                switch (choice)
                {
                    case "1":
                        ShowCatalog();
                        break;
                    case "2":
                        RunExamplesFromDb();
                        break;
                    case "3":
                        RunCustomGraph();
                        break;
                    case "4":
                        ShowHistory();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Некорректный выбор. Повторите ввод.");
                        break;
                }
            }
        }

        private void ShowCatalog()
        {
            var tasks = _db.GetTasks();
            foreach (var t in tasks)
            {
                Console.WriteLine(string.Format("[Задача #{0}] {1} ({2})", t.Id, t.Name, t.Code));
                Console.WriteLine(string.Format("Описание: {0}", t.Description));
                var methods = _db.GetMethodsByTask(t.Id);
                Console.WriteLine("Доступные методы решения в БД:");
                foreach (var m in methods)
                {
                    Console.WriteLine(string.Format("  - [{0}] {1} | Сложность: {2}", m.MethodCode, m.Name, m.Complexity));
                    Console.WriteLine(string.Format("    {0}", m.Description));
                }
            }
        }

        private void RunExamplesFromDb()
        {
            var tasks = _db.GetTasks();
            Console.WriteLine("Доступные задачи:");
            foreach (var t in tasks)
            {
                Console.WriteLine(string.Format("{0}. {1}", t.Id, t.Name));
            }
            Console.Write("Введите номер задачи: ");
            int taskId;
            if (!int.TryParse(Console.ReadLine(), out taskId) || !tasks.Any(x => x.Id == taskId))
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            var examples = _db.GetExamplesByTask(taskId);
            Console.WriteLine("Примеры в базе данных для выбранной задачи:");
            foreach (var ex in examples)
            {
                Console.WriteLine(string.Format("{0}. {1} (вершин: {2})", ex.Id, ex.Title, ex.VertexCount));
            }
            Console.Write("Введите ID примера: ");
            int exId;
            if (!int.TryParse(Console.ReadLine(), out exId)) return;

            var selectedEx = examples.FirstOrDefault(x => x.Id == exId);
            if (selectedEx == null)
            {
                Console.WriteLine("Пример не найден.");
                return;
            }

            int[][] matrix = MatrixSerializer.Deserialize(selectedEx.MatrixJson);
            PrintMatrix(matrix);

            var methods = _db.GetMethodsByTask(taskId);
            Console.WriteLine("Запуск всех методов решения, привязанных к задаче:");
            foreach (var method in methods)
            {
                SolverResult res = ExecuteMethod(method.MethodCode, matrix, selectedEx.StartVertex, selectedEx.EndVertex);
                Console.WriteLine(string.Format("Метод: {0}", method.Name));
                Console.WriteLine(string.Format("Результат: {0}", res.PathDescription));
                Console.WriteLine(string.Format("Целевое значение (вес/длина): {0}", res.OptimalValue));
                Console.WriteLine(string.Format("Время выполнения: {0:F4} мс", res.ExecutionTimeMs));

                _db.SaveCalculation(taskId, method.Id, selectedEx.Id,
                    string.Format("Пример #{0}: {1}", selectedEx.Id, selectedEx.Title), res);
            }
            Console.WriteLine("Все результаты успешно записаны в таблицу CalculationHistory.");
        }

        private void RunCustomGraph()
        {
            var tasks = _db.GetTasks();
            foreach (var t in tasks)
            {
                Console.WriteLine(string.Format("{0}. {1}", t.Id, t.Name));
            }
            Console.Write("Выберите ID задачи: ");
            int taskId;
            if (!int.TryParse(Console.ReadLine(), out taskId)) return;

            var task = tasks.FirstOrDefault(x => x.Id == taskId);
            if (task == null) return;

            Console.Write("Введите количество вершин графа (от 3 до 12): ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n < 3 || n > 12)
            {
                Console.WriteLine("Некорректная размерность.");
                return;
            }

            int[][] matrix = new int[n][];
            Console.WriteLine(string.Format("Введите построчно матрицу весов ({0}x{0}) через пробел (0 — отсутствие ребра):", n));
            for (int i = 0; i < n; i++)
            {
                Console.Write(string.Format("Строка {0}: ", i));
                string line = Console.ReadLine() ?? string.Empty;
                string[] parts = line.Split(new char[] { ' ', '	' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != n)
                {
                    Console.WriteLine("Ошибка: число элементов строки не совпадает с числом вершин.");
                    return;
                }
                matrix[i] = parts.Select(int.Parse).ToArray();
            }

            int startV = 0;
            int endV = n - 1;
            if (task.Code == "SHORTEST_PATH")
            {
                Console.Write(string.Format("Введите начальную вершину (0..{0}): ", n - 1));
                int.TryParse(Console.ReadLine(), out startV);
                Console.Write(string.Format("Введите конечную вершину (0..{0}): ", n - 1));
                int.TryParse(Console.ReadLine(), out endV);
            }

            var methods = _db.GetMethodsByTask(taskId);
            foreach (var method in methods)
            {
                SolverResult res = ExecuteMethod(method.MethodCode, matrix, startV, endV);
                Console.WriteLine(string.Format("Метод: {0}", method.Name));
                Console.WriteLine(string.Format("Маршрут/остов: {0}", res.PathDescription));
                Console.WriteLine(string.Format("Итоговый вес: {0}", res.OptimalValue));
                Console.WriteLine(string.Format("Время: {0:F4} мс", res.ExecutionTimeMs));

                _db.SaveCalculation(taskId, method.Id, null, string.Format("Пользовательский граф ({0} вершин)", n), res);
            }
        }

        private static SolverResult ExecuteMethod(string methodCode, int[][] matrix, int start, int end)
        {
            switch (methodCode)
            {
                case "TSP_BNB":
                    return TspSolver.SolveBranchAndBound(matrix, start);
                case "TSP_NN_2OPT":
                    return TspSolver.SolveNearestNeighbor2Opt(matrix, start);
                case "SP_DIJKSTRA":
                    return ShortestPathSolver.SolveDijkstra(matrix, start, end);
                case "SP_BELLMAN_FORD":
                    return ShortestPathSolver.SolveBellmanFord(matrix, start, end);
                case "MST_PRIM":
                    return MstSolver.SolvePrim(matrix);
                case "MST_KRUSKAL":
                    return MstSolver.SolveKruskal(matrix);
                default:
                    return new SolverResult(false, -1, "Неизвестный код метода", 0);
            }
        }

        private void ShowHistory()
        {
            var history = _db.GetHistory();
            if (history.Count == 0)
            {
                Console.WriteLine("История вычислений пуста.");
                return;
            }

            Console.WriteLine("Журнал истории вычислений:");
            foreach (var h in history)
            {
                Console.WriteLine(string.Format("[{0}] {1} | Задача: {2}", h.Id, h.CalculatedAt, h.TaskName));
                Console.WriteLine(string.Format("    Метод: {0} | Вход: {1}", h.MethodName, h.InputSummary));
                Console.WriteLine(string.Format("    Решение: {0} | Значение: {1} | Время: {2:F4} мс", h.ResultPath, h.OptimalValue, h.ExecutionTimeMs));
            }
        }

        private static void PrintMatrix(int[][] matrix)
        {
            Console.WriteLine("Матрица смежности (весов):");
            for (int i = 0; i < matrix.Length; i++)
            {
                Console.WriteLine("  " + string.Join("	", matrix[i]));
            }
        }
    }
}
