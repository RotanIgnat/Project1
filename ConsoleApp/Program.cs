using System;
using Presenter;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Передаем фабрику создания консоли и делегат для запуска цикла
                CompositionRoot.Run(
                    () => new ConsoleView(),
                    (view) => ((ConsoleView)view).RunMainLoop()
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }
        }
    }
}