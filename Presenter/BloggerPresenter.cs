using System;
using System.Linq;
using Shared;

namespace Presenter
{
    public class BloggerPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        public BloggerPresenter(IView view, IModel model)
        {
            _view = view;
            _model = model;

            _view.LoadRequested += OnLoadRequested;
            _view.AddRequested += OnAddRequested;
            _view.EditRequested += OnEditRequested;
            _view.DeleteRequested += OnDeleteRequested;
            _view.SortRequested += OnSortRequested;
            _view.SortWithPriorityRequested += OnSortWithPriorityRequested;
            _view.FilterRequested += OnFilterRequested;
            _view.SumRequested += OnSumRequested;

            _model.DataChanged += OnDataChanged;
        }

        /// <summary>
        /// Инициализация. Просим Модель загрузить данные. Она выстрелит событием.
        /// </summary>
        public void Initialize()
        {
            UpdatePlatforms();
            _model.LoadData();
        }

        /// <summary>
        /// Единственное место, где Презентер получает данные для отображения.
        /// </summary>
        private void OnDataChanged(object? sender, BloggerEventArgs e)
        {
            UpdatePlatforms();
            _view.ShowBloggers(e.UpdatedList, e.CurrentFilter);
        }

        /// <summary>
        /// По кнопке "Обновить" просто просим Модель перезагрузить данные.
        /// </summary>
        private void OnLoadRequested(object? sender, EventArgs e) => _model.LoadData();

        private void OnAddRequested(object? sender, EventArgs e)
        {
            var data = _view.GetInputData();
            if (string.IsNullOrWhiteSpace(data.Name) || string.IsNullOrWhiteSpace(data.Platform) || string.IsNullOrWhiteSpace(data.Topic))
            {
                _view.ShowError("Заполните все поля.");
                return;
            }
            if (data.Subscribers < 0)
            {
                _view.ShowError("Подписчики не могут быть отрицательными.");
                return;
            }

            var all = _model.GetAllBloggers();
            data.Id = all.Count > 0 ? all.Max(b => b.Id) + 1 : 1;

            _model.AddBlogger(data);
            _view.ShowMessage("Блогер успешно добавлен.");
        }

        private void OnEditRequested(object? sender, EventArgs e)
        {
            var id = _view.GetSelectedId();
            if (id == null) { _view.ShowError("Выберите блогера для редактирования."); return; }

            var data = _view.GetInputData();
            if (string.IsNullOrWhiteSpace(data.Name) || string.IsNullOrWhiteSpace(data.Platform) || string.IsNullOrWhiteSpace(data.Topic))
            {
                _view.ShowError("Заполните все поля.");
                return;
            }

            data.Id = id.Value;
            _model.ChangeBlogger(data);
            _view.ShowMessage("Данные обновлены.");
        }

        private void OnDeleteRequested(object? sender, int id)
        {
            _model.RemoveBlogger(id);
            _view.ShowMessage("Блогер удален.");
        }

        private void OnSortRequested(object? sender, EventArgs e) => _model.SortSubscribers();

        private void OnSortWithPriorityRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            _model.SortSubscribersWithPlatformPriority(platform);
        }

        private void OnFilterRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            _model.FilterByPlatform(platform);
        }

        private void OnSumRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            long sum = _model.GetSubscribersByPlatform(platform);
            _view.ShowMessage($"Платформа \"{platform}\": {sum:N0} подписчиков всего.");
        }

        /// <summary>
        /// Обновляет список платформ (справочные данные).
        /// </summary>
        private void UpdatePlatforms()
        {
            var platforms = _model.GetAllBloggers().Select(b => b.Platform).Distinct().OrderBy(p => p);
            _view.FillPlatforms(platforms);
        }
    }
}