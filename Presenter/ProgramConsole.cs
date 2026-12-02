using System;
using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter
{
    public static class ProgramConsole
    {
        public static void Run()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            var model = kernel.Get<IModel>();

            var view = new ConsoleApp.ConsoleView();
            var presenter = new BloggerPresenter(view, model);
            presenter.Initialize();

            view.RunMainLoop();
        }
    }
}