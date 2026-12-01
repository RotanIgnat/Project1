using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс бизнес логики для Presenter.
    /// </summary>
    public interface IModel
    {
        /// <summary>
        /// Событие, возникающее при изменении данных.
        /// </summary>
        event EventHandler? DataChanged;

        /// <summary>
        /// Добавляет нового блогера.
        /// </summary>
        /// <param name="blogger">Данные блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        void AddBlogger(BloggerDto blogger);

        /// <summary>
        /// Удаляет блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        void RemoveBlogger(int id);

        /// <summary>
        /// Изменяет данные блогера.
        /// </summary>
        /// <param name="blogger">Обновленные данные блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        void ChangeBlogger(BloggerDto blogger);

        /// <summary>
        /// Находит блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>Данные блогера или null.</returns>
        BloggerDto? FindById(int id);

        /// <summary>
        /// Проверяет существование блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>true, если существует.</returns>
        bool IdExists(int id);

        /// <summary>
        /// Возвращает полный список блогеров.
        /// </summary>
        /// <returns>Список блогеров.</returns>
        IReadOnlyList<BloggerDto> GetAllBloggers();

        /// <summary>
        /// Возвращает список блогеров с учетом фильтра и сортировки.
        /// </summary>
        /// <returns>Список блогеров.</returns>
        IReadOnlyList<BloggerDto> ReadTable();

        /// <summary>
        /// Устанавливает фильтр по платформе.
        /// </summary>
        /// <param name="platform">Название платформы.</param>
        /// <returns>Ничего не возвращает.</returns>
        void FilterByPlatform(string platform);

        /// <summary>
        /// Сортирует по убыванию подписчиков.
        /// </summary>
        /// <returns>Ничего не возвращает.</returns>
        void SortSubscribers();

        /// <summary>
        /// Сортирует по подписчикам с приоритетом платформы.
        /// </summary>
        /// <param name="platform">Платформа для приоритета.</param>
        /// <returns>Ничего не возвращает.</returns>
        void SortSubscribersWithPlatformPriority(string platform);

        /// <summary>
        /// Возвращает сумму подписчиков по платформе.
        /// </summary>
        /// <param name="platform">Название платформы.</param>
        /// <returns>Сумма подписчиков.</returns>
        long GetSubscribersByPlatform(string platform);

        /// <summary>
        /// Возвращает текущий активный фильтр.
        /// </summary>
        /// <returns>Название платформы или null.</returns>
        string? GetCurrentFilter();
    }
}