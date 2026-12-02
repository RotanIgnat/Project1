using System;
using System.Runtime.InteropServices;

namespace Presenter
{
    public static class ProgramLauncher
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        const int SW_HIDE = 0;

        [STAThread] // Обязательно для работы WinForms!
        public static void Main()
        {
            Console.Clear();
            Console.WriteLine("=== ВЫБЕРИТЕ РЕЖИМ ЗАПУСКА ===");
            Console.WriteLine("1. Консольное приложение");
            Console.WriteLine("2. Windows Forms");
            Console.WriteLine("0. Выход");
            Console.Write("\nВаш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    ProgramConsole.Run();
                    break;
                case "2":
                    // Скрываем консоль перед запуском формы
                    var handle = GetConsoleWindow();
                    ShowWindow(handle, SW_HIDE);

                    ProgramWinForms.Run();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                    Console.ReadKey();
                    Main(); // Перезапуск меню
                    break;
            }
        }
    }
}