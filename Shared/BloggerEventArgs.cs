using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Аргументы события изменения данных.
    /// </summary>
    public class BloggerEventArgs : EventArgs
    {
        /// <summary>Тип произошедшего изменения.</summary>
        public string ChangeType { get; }

        /// <summary>Актуальный список блогеров (DTO).</summary>
        public IReadOnlyList<BloggerDto> UpdatedList { get; }

        /// <summary>Текущий активный фильтр (если есть).</summary>
        public string? CurrentFilter { get; }

        /// <summary>
        /// Конструктор.
        /// </summary>
        public BloggerEventArgs(string changeType, IReadOnlyList<BloggerDto> updatedList, string? currentFilter)
        {
            ChangeType = changeType;
            UpdatedList = updatedList;
            CurrentFilter = currentFilter;
        }
    }
}