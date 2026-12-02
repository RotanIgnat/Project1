using System;
using System.Collections.Generic;
using System.Linq;
using ModelBloger;
using Shared;

namespace BusinessLogic
{
    public class Logic : IModel
    {
        private readonly IBloggerService _bloggerService;
        private readonly ISortFilterService _sortFilterService;

        public event EventHandler<BloggerEventArgs>? DataChanged;

        public Logic(IBloggerService bloggerService, ISortFilterService sortFilterService)
        {
            _bloggerService = bloggerService;
            _sortFilterService = sortFilterService;
        }

        private BloggerDto ToDto(Blogger b) => new BloggerDto { Id = b.Id, Name = b.Name, Subscribers = b.Subscribers, Platform = b.Platform, Topic = b.Topic };
        private Blogger ToEntity(BloggerDto d) => new Blogger(d.Id, d.Name, d.Subscribers, d.Platform, d.Topic);

        /// <summary>
        /// Внутренний метод: собирает данные и генерирует событие.
        /// </summary>
        private void RaiseDataChanged(string changeType)
        {
            var list = _sortFilterService.ReadTable().Select(ToDto).ToList();
            var filter = _sortFilterService.GetCurrentFilter();
            DataChanged?.Invoke(this, new BloggerEventArgs(changeType, list, filter));
        }

        /// <summary>
        /// Команда от Презентера на загрузку.
        /// </summary>
        public void LoadData()
        {
            RaiseDataChanged("Loaded");
        }

        public void AddBlogger(BloggerDto blogger)
        {
            _bloggerService.AddBlogger(ToEntity(blogger));
            RaiseDataChanged("Added");
        }

        public void RemoveBlogger(int id)
        {
            _bloggerService.RemoveBlogger(id);
            RaiseDataChanged("Deleted");
        }

        public void ChangeBlogger(BloggerDto blogger)
        {
            _bloggerService.Change(blogger.Name, blogger.Id, blogger.Subscribers, blogger.Platform, blogger.Topic);
            RaiseDataChanged("Updated");
        }

        public BloggerDto? FindById(int id)
        {
            var b = _bloggerService.FindById(id);
            return b == null ? null : ToDto(b);
        }

        public bool IdExists(int id) => _bloggerService.IdExists(id);
        public IReadOnlyList<BloggerDto> GetAllBloggers() => _bloggerService.GetAllBloggers().Select(ToDto).ToList();

        public void FilterByPlatform(string platform)
        {
            _sortFilterService.FilterByPlatform(platform);
            RaiseDataChanged("Filtered");
        }

        public void SortSubscribers()
        {
            _sortFilterService.SortSubscribers();
            RaiseDataChanged("Sorted");
        }

        public void SortSubscribersWithPlatformPriority(string platform)
        {
            _sortFilterService.SortSubscribersWithPlatformPriority(platform);
            RaiseDataChanged("Sorted");
        }

        public long GetSubscribersByPlatform(string platform) => _sortFilterService.GetSubscribersByPlatform(platform);
    }
}