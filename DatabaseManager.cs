using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace CombinatorialOptimizer
{
    public sealed class DatabaseManager
    {
        private readonly string _connectionString;

        public DatabaseManager(string dbPath = "combinatorial_optimizer.db")
        {
            _connectionString = string.Format("Data Source={0}", dbPath);
        }

        public void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (var pragmaCmd = connection.CreateCommand())
                {
                    pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                    pragmaCmd.ExecuteNonQuery();
                }

                string ddl = @"
                    CREATE TABLE IF NOT EXISTS Tasks (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Code TEXT NOT NULL UNIQUE,
                        Name TEXT NOT NULL,
                        Description TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS SolutionMethods (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TaskId INTEGER NOT NULL,
                        MethodCode TEXT NOT NULL UNIQUE,
                        Name TEXT NOT NULL,
                        Complexity TEXT NOT NULL,
                        Description TEXT NOT NULL,
                        FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS GraphExamples (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TaskId INTEGER NOT NULL,
                        Title TEXT NOT NULL,
                        VertexCount INTEGER NOT NULL,
                        MatrixJson TEXT NOT NULL,
                        StartVertex INTEGER NOT NULL DEFAULT 0,
                        EndVertex INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS CalculationHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TaskId INTEGER NOT NULL,
                        MethodId INTEGER NOT NULL,
                        ExampleId INTEGER NULL,
                        InputSummary TEXT NOT NULL,
                        ResultPath TEXT NOT NULL,
                        OptimalValue REAL NOT NULL,
                        ExecutionTimeMs REAL NOT NULL,
                        CalculatedAt TEXT NOT NULL,
                        FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE CASCADE,
                        FOREIGN KEY (MethodId) REFERENCES SolutionMethods(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ExampleId) REFERENCES GraphExamples(Id) ON DELETE SET NULL
                    );";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = ddl;
                    cmd.ExecuteNonQuery();
                }

                SeedInitialData(connection);
            }
        }

        private void SeedInitialData(SqliteConnection connection)
        {
            using (var checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM Tasks;";
                object scalar = checkCmd.ExecuteScalar();
                long count = scalar != null ? Convert.ToInt64(scalar) : 0L;
                if (count > 0) return;
            }

            using (var transaction = connection.BeginTransaction())
            {
                long tspTaskId = InsertTask(connection, transaction, "TSP",
                    "Поиск цикла минимальной длины (Задача коммивояжера)",
                    "Поиск гамильтонова цикла минимального суммарного веса, проходящего через все вершины графа по одному разу с возвратом в исходную вершину.");

                long spTaskId = InsertTask(connection, transaction, "SHORTEST_PATH",
                    "Поиск кратчайшего пути в графе",
                    "Определение пути минимального суммарного веса между заданной начальной и конечной вершинами взвешенного графа.");

                long mstTaskId = InsertTask(connection, transaction, "MST",
                    "Поиск минимального связывающего дерева",
                    "Построение связного ациклического подграфа (остовного дерева), соединяющего все вершины графа с минимальным суммарным весом ребер.");

                InsertMethod(connection, transaction, tspTaskId, "TSP_BNB",
                    "Метод ветвей и границ", "O(N!)",
                    "Точный метод перебора с отсечением заведомо неоптимальных ветвей дерева решений.");
                InsertMethod(connection, transaction, tspTaskId, "TSP_NN_2OPT",
                    "Метод ближайшего соседа с оптимизацией 2-opt", "O(N^2)",
                    "Эвристический метод построения начального маршрута с последующим устранением пересечений ребер.");

                InsertMethod(connection, transaction, spTaskId, "SP_DIJKSTRA",
                    "Алгоритм Дейкстры", "O(V^2)",
                    "Жадный алгоритм пошаговой релаксации ребер для графов с неотрицательными весами.");
                InsertMethod(connection, transaction, spTaskId, "SP_BELLMAN_FORD",
                    "Алгоритм Беллмана — Форда", "O(V * E)",
                    "Метод динамического программирования, последовательно релаксирующий все ребра графа.");

                InsertMethod(connection, transaction, mstTaskId, "MST_PRIM",
                    "Алгоритм Прима", "O(V^2)",
                    "Пошаговое наращивание остовного дерева путем присоединения ближайшей внешней вершины.");
                InsertMethod(connection, transaction, mstTaskId, "MST_KRUSKAL",
                    "Алгоритм Краскала", "O(E log E)",
                    "Сортировка ребер по неубыванию веса и добавление ребер без образования циклов.");

                int[][] tspMatrix1 = new int[][]
                {
                    new int[] { 0, 10, 15, 20, 18 },
                    new int[] { 10, 0, 35, 25, 14 },
                    new int[] { 15, 35, 0, 30, 22 },
                    new int[] { 20, 25, 30, 0, 12 },
                    new int[] { 18, 14, 22, 12, 0 }
                };
                InsertExample(connection, transaction, tspTaskId,
                    "Логистическая сеть из 5 городов (полный граф)", 5,
                    MatrixSerializer.Serialize(tspMatrix1), 0, 0);

                int[][] tspMatrix2 = new int[][]
                {
                    new int[] { 0, 12, 29, 22, 13, 24 },
                    new int[] { 12, 0, 19, 3, 25, 6 },
                    new int[] { 29, 19, 0, 21, 23, 28 },
                    new int[] { 22, 3, 21, 0, 4, 5 },
                    new int[] { 13, 25, 23, 4, 0, 16 },
                    new int[] { 24, 6, 28, 5, 16, 0 }
                };
                InsertExample(connection, transaction, tspTaskId,
                    "Маршрутизация курьера по 6 пунктам доставки", 6,
                    MatrixSerializer.Serialize(tspMatrix2), 0, 0);

                int[][] spMatrix1 = new int[][]
                {
                    new int[] { 0, 4, 2, 0, 0, 0 },
                    new int[] { 4, 0, 1, 5, 0, 0 },
                    new int[] { 2, 1, 0, 8, 10, 0 },
                    new int[] { 0, 5, 8, 0, 2, 6 },
                    new int[] { 0, 0, 10, 2, 0, 3 },
                    new int[] { 0, 0, 0, 6, 3, 0 }
                };
                InsertExample(connection, transaction, spTaskId,
                    "Транспортная сеть из 6 узлов (путь из вершины 0 в 5)", 6,
                    MatrixSerializer.Serialize(spMatrix1), 0, 5);

                int[][] mstMatrix1 = new int[][]
                {
                    new int[] { 0, 2, 0, 6, 0 },
                    new int[] { 2, 0, 3, 8, 5 },
                    new int[] { 0, 3, 0, 0, 7 },
                    new int[] { 6, 8, 0, 0, 9 },
                    new int[] { 0, 5, 7, 9, 0 }
                };
                InsertExample(connection, transaction, mstTaskId,
                    "Прокладка оптоволоконной сети между 5 узлами связи", 5,
                    MatrixSerializer.Serialize(mstMatrix1), 0, 0);

                transaction.Commit();
            }
        }

        private static long InsertTask(SqliteConnection conn, SqliteTransaction tx, string code, string name, string desc)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Tasks (Code, Name, Description)
                    VALUES ($code, $name, $desc);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$code", code);
                cmd.Parameters.AddWithValue("$name", name);
                cmd.Parameters.AddWithValue("$desc", desc);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt64(result) : 0L;
            }
        }

        private static void InsertMethod(SqliteConnection conn, SqliteTransaction tx, long taskId, string code, string name, string complexity, string desc)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO SolutionMethods (TaskId, MethodCode, Name, Complexity, Description)
                    VALUES ($tid, $code, $name, $comp, $desc);";
                cmd.Parameters.AddWithValue("$tid", taskId);
                cmd.Parameters.AddWithValue("$code", code);
                cmd.Parameters.AddWithValue("$name", name);
                cmd.Parameters.AddWithValue("$comp", complexity);
                cmd.Parameters.AddWithValue("$desc", desc);
                cmd.ExecuteNonQuery();
            }
        }

        private static void InsertExample(SqliteConnection conn, SqliteTransaction tx, long taskId, string title, int vCount, string matrixJson, int startV, int endV)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO GraphExamples (TaskId, Title, VertexCount, MatrixJson, StartVertex, EndVertex)
                    VALUES ($tid, $title, $vc, $json, $sv, $ev);";
                cmd.Parameters.AddWithValue("$tid", taskId);
                cmd.Parameters.AddWithValue("$title", title);
                cmd.Parameters.AddWithValue("$vc", vCount);
                cmd.Parameters.AddWithValue("$json", matrixJson);
                cmd.Parameters.AddWithValue("$sv", startV);
                cmd.Parameters.AddWithValue("$ev", endV);
                cmd.ExecuteNonQuery();
            }
        }

        public List<TaskItem> GetTasks()
        {
            var list = new List<TaskItem>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Code, Name, Description FROM Tasks ORDER BY Id;";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new TaskItem(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)));
                        }
                    }
                }
            }
            return list;
        }

        public List<SolutionMethodItem> GetMethodsByTask(int taskId)
        {
            var list = new List<SolutionMethodItem>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT Id, TaskId, MethodCode, Name, Complexity, Description
                        FROM SolutionMethods
                        WHERE TaskId = $tid
                        ORDER BY Id;";
                    cmd.Parameters.AddWithValue("$tid", taskId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new SolutionMethodItem(
                                r.GetInt32(0), r.GetInt32(1), r.GetString(2),
                                r.GetString(3), r.GetString(4), r.GetString(5)));
                        }
                    }
                }
            }
            return list;
        }

        public List<GraphExampleItem> GetExamplesByTask(int taskId)
        {
            var list = new List<GraphExampleItem>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT Id, TaskId, Title, VertexCount, MatrixJson, StartVertex, EndVertex
                        FROM GraphExamples
                        WHERE TaskId = $tid
                        ORDER BY Id;";
                    cmd.Parameters.AddWithValue("$tid", taskId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new GraphExampleItem(
                                r.GetInt32(0), r.GetInt32(1), r.GetString(2),
                                r.GetInt32(3), r.GetString(4), r.GetInt32(5), r.GetInt32(6)));
                        }
                    }
                }
            }
            return list;
        }

        public void SaveCalculation(int taskId, int methodId, int? exampleId, string inputSummary, SolverResult result)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO CalculationHistory
                            (TaskId, MethodId, ExampleId, InputSummary, ResultPath, OptimalValue, ExecutionTimeMs, CalculatedAt)
                        VALUES
                            ($tid, $mid, $eid, $input, $path, $val, $time, $date);";
                    cmd.Parameters.AddWithValue("$tid", taskId);
                    cmd.Parameters.AddWithValue("$mid", methodId);
                    if (exampleId.HasValue)
                        cmd.Parameters.AddWithValue("$eid", exampleId.Value);
                    else
                        cmd.Parameters.AddWithValue("$eid", DBNull.Value);

                    cmd.Parameters.AddWithValue("$input", inputSummary);
                    cmd.Parameters.AddWithValue("$path", result.PathDescription);
                    cmd.Parameters.AddWithValue("$val", result.OptimalValue);
                    cmd.Parameters.AddWithValue("$time", result.ExecutionTimeMs);
                    cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<CalculationHistoryItem> GetHistory(int limit = 30)
        {
            var list = new List<CalculationHistoryItem>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT h.Id, t.Name, m.Name, h.InputSummary, h.ResultPath, h.OptimalValue, h.ExecutionTimeMs, h.CalculatedAt
                        FROM CalculationHistory h
                        JOIN Tasks t ON h.TaskId = t.Id
                        JOIN SolutionMethods m ON h.MethodId = m.Id
                        ORDER BY h.Id DESC
                        LIMIT $lim;";
                    cmd.Parameters.AddWithValue("$lim", limit);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new CalculationHistoryItem(
                                r.GetInt32(0), r.GetString(1), r.GetString(2),
                                r.GetString(3), r.GetString(4), r.GetDouble(5),
                                r.GetDouble(6), r.GetString(7)));
                        }
                    }
                }
            }
            return list;
        }
    }
}
