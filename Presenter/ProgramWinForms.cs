using System;
using System.Windows.Forms;
using BusinessLogic;
using Ninject;
using Shared;

namespace Presenter
{
    public static class ProgramWinForms
    {
        public static void Run()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            var model = kernel.Get<IModel>();

            var view = new WindowsForms.Form1();
            var presenter = new BloggerPresenter(view, model);
            presenter.Initialize();

            Application.Run(view);
        }
    }
}