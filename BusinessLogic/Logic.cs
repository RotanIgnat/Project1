using System;
using System.Collections.Generic;
using System.Linq;
using ModelBloger;
using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Главный класс бизнес-логики.
    /// </summary>
    public class Logic : IModel
    {
        private readonly IBloggerService _bloggerService;
        private readonly ISortFilterService _sortFilterService;

        /// <summary>
        /// Событие, возникающее при изменении данных.
        /// </summary>
        public event EventHandler? DataChanged;

        /// <summary>
        /// Конструктор с внедрением зависимостей.
        /// </summary>
        public Logic(IBloggerService bloggerService, ISortFilterService sortFilterService)
        {
            _bloggerService = bloggerService;
            _sortFilterService = sortFilterService;
        }

        /// <summary>
        /// Преобразует доменную модель в DTO.
        /// </summary>
        private BloggerDto ToDto(Blogger b) => new BloggerDto
        {
            Id = b.Id,
            Name = b.Name,
            Subscribers = b.Subscribers,
            Platform = b.Platform,
            Topic = b.Topic
        };

        /// <summary>
        /// Преобразует DTO в доменную модель.
        /// </summary>
        private Blogger ToEntity(BloggerDto d) => new Blogger(d.Id, d.Name, d.Subscribers, d.Platform, d.Topic);

        // Реализация методов IModel

        /// <summary>
        /// Добавляет нового блогера.
        /// </summary>
        /// <param name="blogger">Данные блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        public void AddBlogger(BloggerDto blogger)
        {
            _bloggerService.AddBlogger(ToEntity(blogger));
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Удаляет блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        public void RemoveBlogger(int id)
        {
            _bloggerService.RemoveBlogger(id);
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Изменяет данные блогера.
        /// </summary>
        /// <param name="blogger">Обновленные данные блогера.</param>
        /// <returns>Ничего не возвращает.</returns>
        public void ChangeBlogger(BloggerDto blogger)
        {
            _bloggerService.Change(blogger.Name, blogger.Id, blogger.Subscribers, blogger.Platform, blogger.Topic);
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Находит блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>Данные блогера или null.</returns>
        public BloggerDto? FindById(int id)
        {
            var b = _bloggerService.FindById(id);
            return b == null ? null : ToDto(b);
        }

        /// <summary>
        /// Проверяет существование блогера по ID.
        /// </summary>
        /// <param name="id">ID блогера.</param>
        /// <returns>true, если существует.</returns>
        public bool IdExists(int id) => _bloggerService.IdExists(id);

        /// <summary>
        /// Возвращает полный список блогеров.
        /// </summary>
        /// <returns>Список блогеров.</returns>
        public IReadOnlyList<BloggerDto> GetAllBloggers() =>
            _bloggerService.GetAllBloggers().Select(ToDto).ToList();

        /// <summary>
        /// Возвращает список блогеров с учетом фильтра и сортировки.
        /// </summary>
        /// <returns>Список блогеров.</returns>
        public IReadOnlyList<BloggerDto> ReadTable() =>
            _sortFilterService.ReadTable().Select(ToDto).ToList();

        /// <summary>
        /// Устанавливает фильтр по платформе.
        /// </summary>
        /// <param name="platform">Название платформы.</param>
        /// <returns>Ничего не возвращает.</returns>
        public void FilterByPlatform(string platform)
        {
            _sortFilterService.FilterByPlatform(platform);
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Сортирует по убыванию подписчиков.
        /// </summary>
        /// <returns>Ничего не возвращает.</returns>
        public void SortSubscribers()
        {
            _sortFilterService.SortSubscribers();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Сортирует по подписчикам с приоритетом платформы.
        /// </summary>
        /// <param name="platform">Платформа для приоритета.</param>
        /// <returns>Ничего не возвращает.</returns>
        public void SortSubscribersWithPlatformPriority(string platform)
        {
            _sortFilterService.SortSubscribersWithPlatformPriority(platform);
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Возвращает сумму подписчиков по платформе.
        /// </summary>
        /// <param name="platform">Название платформы.</param>
        /// <returns>Сумма подписчиков.</returns>
        public long GetSubscribersByPlatform(string platform) =>
            _sortFilterService.GetSubscribersByPlatform(platform);

        /// <summary>
        /// Возвращает текущий активный фильтр.
        /// </summary>
        /// <returns>Название платформы или null.</returns>
        public string? GetCurrentFilter() =>
            _sortFilterService.GetCurrentFilter();

        // Методы из старого ILogic

        /// <summary>
        /// Сбрасывает фильтр по платформе.
        /// </summary>
        /// <returns>Ничего не возвращает.</returns>
        public void ClearFilter()
        {
            _sortFilterService.ClearFilter();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}