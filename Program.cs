
using System;
using System.Text;

namespace CombinatorialOptimizer
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Запуск модульных тестов
            if (args.Length > 0 &&
                string.Equals(args[0], "--test",
                    StringComparison.OrdinalIgnoreCase))
            {
                return UnitTests.RunAll();
            }

            // Обычный запуск приложения
            var db = new DatabaseManager();
            db.InitializeDatabase();

            var ui = new ConsoleInterface(db);
            ui.Run();

            return 0;
        }
    }
}
