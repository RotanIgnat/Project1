using System;
using System.Collections.Generic;
using System.Linq;
using Shared;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное представление, реализующее IView.
    /// </summary>
    public class ConsoleView : IView
    {
        public event EventHandler? LoadRequested;
        public event EventHandler? AddRequested;
        public event EventHandler? EditRequested;
        public event EventHandler<int>? DeleteRequested;
        public event EventHandler? SortRequested;
        public event EventHandler<string>? SortWithPriorityRequested;
        public event EventHandler<string>? FilterRequested;
        public event EventHandler<string>? SumRequested;

        private List<string> _availablePlatforms = new List<string>();

        /// <summary>
        /// Главный цикл консоли.
        /// </summary>
        public void RunMainLoop()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("1. Вывести список блогеров");
                Console.WriteLine("2. Добавить нового блогера");
                Console.WriteLine("3. Удалить блогера по ID");
                Console.WriteLine("4. Редактировать блогера по ID");
                Console.WriteLine("5. Отсортировать по количеству подписчиков");
                Console.WriteLine("6. Фильтрация по платформе");
                Console.WriteLine("7. Сортировка с приоритетом платформы");
                Console.WriteLine("8. Сумма подписчиков по платформе");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": LoadRequested?.Invoke(this, EventArgs.Empty); WaitForKey(); break;
                    case "2": AddRequested?.Invoke(this, EventArgs.Empty); WaitForKey(); break;
                    case "3":
                        Console.Write("Введите ID: ");
                        if (int.TryParse(Console.ReadLine(), out int delId)) DeleteRequested?.Invoke(this, delId);
                        WaitForKey();
                        break;
                    case "4": EditRequested?.Invoke(this, EventArgs.Empty); WaitForKey(); break;
                    case "5": SortRequested?.Invoke(this, EventArgs.Empty); WaitForKey(); break;
                    case "6":
                        var fPlatform = GetSelectedPlatform();
                        if (fPlatform != null) FilterRequested?.Invoke(this, fPlatform);
                        WaitForKey();
                        break;
                    case "7":
                        var sPlatform = GetSelectedPlatform();
                        if (sPlatform != null) SortWithPriorityRequested?.Invoke(this, sPlatform);
                        WaitForKey();
                        break;
                    case "8":
                        var sumPlatform = GetSelectedPlatform();
                        if (sumPlatform != null) SumRequested?.Invoke(this, sumPlatform);
                        WaitForKey();
                        break;
                    case "0": isRunning = false; break;
                }
            }
        }

        /// <summary>
        /// Отображает список блогеров.
        /// </summary>
        public void ShowBloggers(IReadOnlyList<BloggerDto> bloggers, string? currentFilter)
        {
            if (currentFilter != null) Console.WriteLine($"[Фильтр: {currentFilter}]");

            if (bloggers.Count == 0) { Console.WriteLine("Список пуст."); return; }

            Console.WriteLine("{0,-5} | {1,-20} | {2,-15} | {3,-12} | {4,-15}", "ID", "Имя", "Подписчики", "Платформа", "Тематика");
            Console.WriteLine(new string('-', 75));
            foreach (var b in bloggers)
            {
                Console.WriteLine("{0,-5} | {1,-20} | {2,-15:N0} | {3,-12} | {4,-15}", b.Id, b.Name, b.Subscribers, b.Platform, b.Topic);
            }
        }

        /// <summary>
        /// Заполняет список доступных платформ.
        /// </summary>
        public void FillPlatforms(IEnumerable<string> platforms) => _availablePlatforms = platforms.ToList();

        /// <summary>
        /// Показывает сообщение.
        /// </summary>
        public void ShowMessage(string message) => Console.WriteLine($"\n[УСПЕХ] {message}");

        /// <summary>
        /// Показывает ошибку.
        /// </summary>
        public void ShowError(string error) => Console.WriteLine($"\n[ОШИБКА] {error}");

        /// <summary>
        /// Получает данные, введенные пользователем.
        /// </summary>
        public BloggerDto GetInputData()
        {
            Console.Write("Введите имя: "); string name = Console.ReadLine() ?? "";
            Console.Write("Введите подписчиков: "); int.TryParse(Console.ReadLine(), out int subs);
            Console.Write("Введите платформу: "); string platform = Console.ReadLine() ?? "";
            Console.Write("Введите тематику: "); string topic = Console.ReadLine() ?? "";

            return new BloggerDto { Name = name, Subscribers = subs, Platform = platform, Topic = topic };
        }

        /// <summary>
        /// Получает ID выбранного блогера.
        /// </summary>
        public int? GetSelectedId()
        {
            Console.Write("Введите ID блогера: ");
            if (int.TryParse(Console.ReadLine(), out int id)) return id;
            return null;
        }

        /// <summary>
        /// Получает выбранную платформу.
        /// </summary>
        public string? GetSelectedPlatform()
        {
            Console.WriteLine("Доступные платформы:");
            for (int i = 0; i < _availablePlatforms.Count; i++) Console.WriteLine($"  {i + 1}. {_availablePlatforms[i]}");
            Console.Write("Выберите номер: ");

            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= _availablePlatforms.Count)
                return _availablePlatforms[num - 1];
            return null;
        }

        /// <summary>
        /// Ждет нажатия клавиши для продолжения.
        /// </summary>
        private void WaitForKey()
        {
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}