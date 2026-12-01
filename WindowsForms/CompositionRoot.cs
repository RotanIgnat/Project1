using BusinessLogic;
using Ninject;
using Shared;
using Presenter;

namespace WindowsForms
{
    /// <summary>
    /// Точка сборки для WinForms.
    /// </summary>
    public static class CompositionRoot
    {
        /// <summary>
        /// Запуск приложения.
        /// </summary>
        public static void Run()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            var model = kernel.Get<IModel>();
            var view = new Form1();
            var presenter = new BloggerPresenter(view, model);

            presenter.Initialize();
            System.Windows.Forms.Application.Run(view);
        }
    }
}