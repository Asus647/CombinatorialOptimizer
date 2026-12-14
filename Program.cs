using System;
using System.Text;

namespace CombinatorialOptimizer
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var db = new DatabaseManager();
            db.InitializeDatabase();

            var ui = new ConsoleInterface(db);
            ui.Run();
        }
    }
}
