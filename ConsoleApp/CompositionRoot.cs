using BusinessLogic;
using Ninject;
using Shared;
using Presenter;

namespace ConsoleApp
{
    /// <summary>
    /// Точка сборки для Консоли.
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
            var view = new ConsoleView();
            var presenter = new BloggerPresenter(view, model);

            presenter.Initialize();
            view.RunMainLoop();
        }
    }
}