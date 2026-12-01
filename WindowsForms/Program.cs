using System;
using System.Windows.Forms;
using Presenter;

namespace WindowsForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Передаем фабрику создания формы и делегат для запуска Application.Run
                CompositionRoot.Run(
                    () => new Form1(),
                    (view) => Application.Run((Form)view)
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Критическая ошибка");
            }
        }
    }
}