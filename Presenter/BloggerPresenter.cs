using System;
using System.Linq;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Презентер, связывающий View и Model.
    /// </summary>
    public class BloggerPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        /// <summary>
        /// Конструктор с внедрением зависимостей.
        /// </summary>
        /// <param name="view">Представление.</param>
        /// <param name="model">Бизнес-логика.</param>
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
        /// Инициализация при запуске.
        /// </summary>
        public void Initialize()
        {
            UpdatePlatforms();
            UpdateView();
        }

        /// <summary>
        /// Обработчик события изменения данных в Model.
        /// </summary>
        private void OnDataChanged(object? sender, EventArgs e)
        {
            UpdatePlatforms();
            UpdateView();
        }

        /// <summary>
        /// Обработчик запроса на загрузку данных.
        /// </summary>
        private void OnLoadRequested(object? sender, EventArgs e) => UpdateView();

        /// <summary>
        /// Обработчик запроса на добавление блогера.
        /// </summary>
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

            // Автогенерация ID
            var all = _model.GetAllBloggers();
            data.Id = all.Count > 0 ? all.Max(b => b.Id) + 1 : 1;

            _model.AddBlogger(data);
            _view.ShowMessage("Блогер успешно добавлен.");
        }

        /// <summary>
        /// Обработчик запроса на изменение блогера.
        /// </summary>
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

        /// <summary>
        /// Обработчик запроса на удаление блогера.
        /// </summary>
        private void OnDeleteRequested(object? sender, int id)
        {
            _model.RemoveBlogger(id);
            _view.ShowMessage("Блогер удален.");
        }

        /// <summary>
        /// Обработчик запроса на сортировку по подписчикам.
        /// </summary>
        private void OnSortRequested(object? sender, EventArgs e) => _model.SortSubscribers();

        /// <summary>
        /// Обработчик запроса на сортировку с приоритетом платформы.
        /// </summary>
        private void OnSortWithPriorityRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            _model.SortSubscribersWithPlatformPriority(platform);
        }

        /// <summary>
        /// Обработчик запроса на фильтрацию по платформе.
        /// </summary>
        private void OnFilterRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            _model.FilterByPlatform(platform);
        }

        /// <summary>
        /// Обработчик запроса на подсчет суммы подписчиков.
        /// </summary>
        private void OnSumRequested(object? sender, string platform)
        {
            if (string.IsNullOrEmpty(platform)) { _view.ShowError("Выберите платформу."); return; }
            long sum = _model.GetSubscribersByPlatform(platform);
            _view.ShowMessage($"Платформа \"{platform}\": {sum:N0} подписчиков всего.");
        }

        /// <summary>
        /// Обновляет список блогеров в View.
        /// </summary>
        private void UpdateView() => _view.ShowBloggers(_model.ReadTable(), _model.GetCurrentFilter());

        /// <summary>
        /// Обновляет список доступных платформ в View.
        /// </summary>
        private void UpdatePlatforms()
        {
            var platforms = _model.GetAllBloggers().Select(b => b.Platform).Distinct().OrderBy(p => p);
            _view.FillPlatforms(platforms);
        }
    }
}