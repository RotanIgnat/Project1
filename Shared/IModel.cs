using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс бизнес-логики (Model) для Presenter.
    /// </summary>
    public interface IModel
    {
        /// <summary>Событие, сообщающее об изменении данных.</summary>
        event EventHandler<BloggerEventArgs>? DataChanged;

        /// <summary>Команда: загрузить/обновить данные (вызовет событие DataChanged).</summary>
        void LoadData();

        /// <summary>Добавляет нового блогера.</summary>
        void AddBlogger(BloggerDto blogger);

        /// <summary>Удаляет блогера по ID.</summary>
        void RemoveBlogger(int id);

        /// <summary>Изменяет данные блогера.</summary>
        void ChangeBlogger(BloggerDto blogger);

        /// <summary>Находит блогера по ID.</summary>
        BloggerDto? FindById(int id);

        /// <summary>Проверяет существование блогера по ID.</summary>
        bool IdExists(int id);

        /// <summary>Возвращает полный список блогеров.</summary>
        IReadOnlyList<BloggerDto> GetAllBloggers();

        /// <summary>Устанавливает фильтр по платформе.</summary>
        void FilterByPlatform(string platform);

        /// <summary>Сортирует по убыванию подписчиков.</summary>
        void SortSubscribers();

        /// <summary>Сортирует по подписчикам с приоритетом платформы.</summary>
        void SortSubscribersWithPlatformPriority(string platform);

        /// <summary>Возвращает сумму подписчиков по платформе.</summary>
        long GetSubscribersByPlatform(string platform);
    }
}