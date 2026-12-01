using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления (View).
    /// </summary>
    public interface IView
    {
        /// <summary>Событие: запрос на загрузку данных.</summary>
        event EventHandler? LoadRequested;

        /// <summary>Событие: запрос на добавление блогера.</summary>
        event EventHandler? AddRequested;

        /// <summary>Событие: запрос на изменение блогера.</summary>
        event EventHandler? EditRequested;

        /// <summary>Событие: запрос на удаление блогера.</summary>
        event EventHandler<int>? DeleteRequested;

        /// <summary>Событие: запрос на сортировку по подписчикам.</summary>
        event EventHandler? SortRequested;

        /// <summary>Событие: запрос на сортировку с приоритетом платформы.</summary>
        event EventHandler<string>? SortWithPriorityRequested;

        /// <summary>Событие: запрос на фильтрацию по платформе.</summary>
        event EventHandler<string>? FilterRequested;

        /// <summary>Событие: запрос на подсчет суммы подписчиков.</summary>
        event EventHandler<string>? SumRequested;

        /// <summary>Отображает список блогеров.</summary>
        void ShowBloggers(IReadOnlyList<BloggerDto> bloggers, string? currentFilter);

        /// <summary>Заполняет список доступных платформ.</summary>
        void FillPlatforms(IEnumerable<string> platforms);

        /// <summary>Показывает сообщение.</summary>
        void ShowMessage(string message);

        /// <summary>Показывает ошибку.</summary>
        void ShowError(string error);

        /// <summary>Получает данные, введенные пользователем.</summary>
        BloggerDto GetInputData();

        /// <summary>Получает ID выбранного блогера.</summary>
        int? GetSelectedId();

        /// <summary>Получает выбранную платформу.</summary>
        string? GetSelectedPlatform();
    }
}