using System;

namespace ConsoleApp
{
    internal class Program
    {
        /// <summary>
        /// Главная точка входа для консольного приложения.
        /// </summary>
        static void Main(string[] args)
        {
            try
            {
                CompositionRoot.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }
        }
    }
}