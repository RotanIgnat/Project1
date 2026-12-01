using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Shared;

namespace WindowsForms
{
    /// <summary>
    /// Главная форма приложения, реализующая IView.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        public event EventHandler? LoadRequested;
        public event EventHandler? AddRequested;
        public event EventHandler? EditRequested;
        public event EventHandler<int>? DeleteRequested;
        public event EventHandler? SortRequested;
        public event EventHandler<string>? SortWithPriorityRequested;
        public event EventHandler<string>? FilterRequested;
        public event EventHandler<string>? SumRequested;

        /// <summary>
        /// Конструктор формы.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += (s, e) => AddRequested?.Invoke(this, EventArgs.Empty);
            btnEdit.Click += (s, e) => EditRequested?.Invoke(this, EventArgs.Empty);
            btnDelete.Click += (s, e) =>
            {
                var id = GetSelectedId();
                if (id.HasValue) DeleteRequested?.Invoke(this, id.Value);
                else ShowError("Выберите блогера.");
            };
            btnSort.Click += (s, e) =>
            {
                string? platform = GetSelectedPlatform();
                if (chkPriorityPlatform.Checked && !string.IsNullOrEmpty(platform))
                    SortWithPriorityRequested?.Invoke(this, platform);
                else if (chkPriorityPlatform.Checked && string.IsNullOrEmpty(platform))
                    ShowError("Выберите платформу для фильтра.");
                else if (!chkPriorityPlatform.Checked)
                    SortRequested?.Invoke(this, EventArgs.Empty);
            };
            button1.Click += (s, e) =>
            {
                string? platform = GetSelectedPlatform();
                if (!string.IsNullOrEmpty(platform)) SumRequested?.Invoke(this, platform);
                else ShowError("Выберите платформу.");
            };

            TableYouTubers.SelectionChanged += TableYouTubers_SelectionChanged;
        }

        /// <summary>
        /// Отображает список блогеров.
        /// </summary>
        public void ShowBloggers(IReadOnlyList<BloggerDto> bloggers, string? currentFilter)
        {
            TableYouTubers.DataSource = null;
            TableYouTubers.DataSource = bloggers.ToList();
            TableYouTubers.AutoGenerateColumns = true;
            TableYouTubers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (TableYouTubers.Columns["Id"] != null) TableYouTubers.Columns["Id"].HeaderText = "ID";
            if (TableYouTubers.Columns["Name"] != null) TableYouTubers.Columns["Name"].HeaderText = "Имя";
            if (TableYouTubers.Columns["Subscribers"] != null) TableYouTubers.Columns["Subscribers"].HeaderText = "Подписчики";
            if (TableYouTubers.Columns["Platform"] != null) TableYouTubers.Columns["Platform"].HeaderText = "Платформа";
            if (TableYouTubers.Columns["Topic"] != null) TableYouTubers.Columns["Topic"].HeaderText = "Тема";

            this.Text = currentFilter != null ? $"Блогеры (Фильтр: {currentFilter})" : "Блогеры";

            if (TableYouTubers.Rows.Count > 0) TableYouTubers.Rows[0].Selected = true;
        }

        /// <summary>
        /// Заполняет список доступных платформ.
        /// </summary>
        public void FillPlatforms(IEnumerable<string> platforms)
        {
            string? oldChoice = cmbSortPlatform.SelectedItem as string;
            cmbSortPlatform.Items.Clear();

            foreach (var p in platforms)
                cmbSortPlatform.Items.Add(p);

            if (oldChoice != null && cmbSortPlatform.Items.Contains(oldChoice))
                cmbSortPlatform.SelectedItem = oldChoice;
            else if (cmbSortPlatform.Items.Count > 0)
                cmbSortPlatform.SelectedIndex = 0;
        }

        /// <summary>
        /// Показывает сообщение.
        /// </summary>
        public void ShowMessage(string message) => MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

        /// <summary>
        /// Показывает ошибку.
        /// </summary>
        public void ShowError(string error) => MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        /// <summary>
        /// Получает данные, введенные пользователем.
        /// </summary>
        public BloggerDto GetInputData()
        {
            int.TryParse(textBoxSubscribers.Text, out int subs);
            return new BloggerDto
            {
                Name = textName.Text.Trim(),
                Subscribers = subs,
                Platform = textBoxPlatform.Text.Trim(),
                Topic = textBoxTopic.Text.Trim()
            };
        }

        /// <summary>
        /// Получает ID выбранного блогера.
        /// </summary>
        public int? GetSelectedId()
        {
            if (TableYouTubers.CurrentRow?.DataBoundItem is BloggerDto dto) return dto.Id;
            return null;
        }

        /// <summary>
        /// Получает выбранную платформу.
        /// </summary>
        public string? GetSelectedPlatform() => cmbSortPlatform.SelectedItem as string;

        /// <summary>
        /// Обработчик смены выделенной строки в таблице.
        /// </summary>
        private void TableYouTubers_SelectionChanged(object? sender, EventArgs e)
        {
            if (TableYouTubers.CurrentRow?.DataBoundItem is BloggerDto b)
            {
                textName.Text = b.Name;
                textBoxSubscribers.Text = b.Subscribers.ToString();
                textBoxPlatform.Text = b.Platform;
                textBoxTopic.Text = b.Topic;
            }
        }

        /// <summary>
        /// Обработчик изменения галочки приоритета платформы.
        /// </summary>
        private void chkPriorityPlatform_CheckedChanged(object sender, EventArgs e) { }
    }
}