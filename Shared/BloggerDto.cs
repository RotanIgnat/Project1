namespace Shared
{
    /// <summary>
    /// DTO для передачи данных о блогере между слоями.
    /// </summary>
    public class BloggerDto
    {
        /// <summary>Уникальный идентификатор.</summary>
        public int Id { get; set; }

        /// <summary>Имя блогера.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Количество подписчиков.</summary>
        public int Subscribers { get; set; }

        /// <summary>Платформа.</summary>
        public string Platform { get; set; } = string.Empty;

        /// <summary>Тематика.</summary>
        public string Topic { get; set; } = string.Empty;
    }
}