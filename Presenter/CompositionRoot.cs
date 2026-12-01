using System;
using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Точка сборки (Composition Root).
    /// </summary>
    public static class CompositionRoot
    {
        /// <summary>
        /// Собирает зависимости и запускает приложение.
        /// </summary>
        /// <param name="viewFactory">Фабрика для создания View.</param>
        /// <param name="runAction">Действие для запуска цикла приложения.</param>
        public static void Run(Func<IView> viewFactory, Action<IView> runAction)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            var model = kernel.Get<IModel>();

            var view = viewFactory();
            var presenter = new BloggerPresenter(view, model);

            presenter.Initialize();
            runAction(view);
        }
    }
}