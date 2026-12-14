using System;
using System.Linq;

namespace CombinatorialOptimizer
{
    public sealed class TaskItem
    {
        public int Id { get; }
        public string Code { get; }
        public string Name { get; }
        public string Description { get; }

        public TaskItem(int id, string code, string name, string description)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
        }
    }

    public sealed class SolutionMethodItem
    {
        public int Id { get; }
        public int TaskId { get; }
        public string MethodCode { get; }
        public string Name { get; }
        public string Complexity { get; }
        public string Description { get; }

        public SolutionMethodItem(int id, int taskId, string methodCode, string name, string complexity, string description)
        {
            Id = id;
            TaskId = taskId;
            MethodCode = methodCode;
            Name = name;
            Complexity = complexity;
            Description = description;
        }
    }

    public sealed class GraphExampleItem
    {
        public int Id { get; }
        public int TaskId { get; }
        public string Title { get; }
        public int VertexCount { get; }
        public string MatrixJson { get; }
        public int StartVertex { get; }
        public int EndVertex { get; }

        public GraphExampleItem(int id, int taskId, string title, int vertexCount, string matrixJson, int startVertex, int endVertex)
        {
            Id = id;
            TaskId = taskId;
            Title = title;
            VertexCount = vertexCount;
            MatrixJson = matrixJson;
            StartVertex = startVertex;
            EndVertex = endVertex;
        }
    }

    public sealed class CalculationHistoryItem
    {
        public int Id { get; }
        public string TaskName { get; }
        public string MethodName { get; }
        public string InputSummary { get; }
        public string ResultPath { get; }
        public double OptimalValue { get; }
        public double ExecutionTimeMs { get; }
        public string CalculatedAt { get; }

        public CalculationHistoryItem(int id, string taskName, string methodName, string inputSummary, string resultPath, double optimalValue, double executionTimeMs, string calculatedAt)
        {
            Id = id;
            TaskName = taskName;
            MethodName = methodName;
            InputSummary = inputSummary;
            ResultPath = resultPath;
            OptimalValue = optimalValue;
            ExecutionTimeMs = executionTimeMs;
            CalculatedAt = calculatedAt;
        }
    }

    public sealed class SolverResult
    {
        public bool IsSuccess { get; }
        public double OptimalValue { get; }
        public string PathDescription { get; }
        public double ExecutionTimeMs { get; }

        public SolverResult(bool isSuccess, double optimalValue, string pathDescription, double executionTimeMs)
        {
            IsSuccess = isSuccess;
            OptimalValue = optimalValue;
            PathDescription = pathDescription;
            ExecutionTimeMs = executionTimeMs;
        }
    }

    public static class MatrixSerializer
    {
        public static string Serialize(int[][] matrix)
        {
            var rows = matrix.Select(row => "[" + string.Join(",", row) + "]");
            return "[" + string.Join(",", rows) + "]";
        }

        public static int[][] Deserialize(string json)
        {
            string trimmed = json.Trim();
            if (trimmed.StartsWith("[[")) trimmed = trimmed.Substring(2);
            if (trimmed.EndsWith("]]")) trimmed = trimmed.Substring(0, trimmed.Length - 2);

            string[] rowStrings = trimmed.Split(new string[] { "],[" }, StringSplitOptions.None);
            int[][] matrix = new int[rowStrings.Length][];
            for (int i = 0; i < rowStrings.Length; i++)
            {
                matrix[i] = rowStrings[i]
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.Parse(s.Trim()))
                    .ToArray();
            }
            return matrix;
        }
    }
}
