using Ninject.Modules;
using DataAccessLayer;
using ModelBloger;
using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Модуль конфигурации DI-контейнера.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Загружает зависимости.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Blogger>>().To<EntityRepository>().InSingletonScope();
            Bind<IBloggerService>().To<BloggerService>();
            Bind<ISortFilterService>().To<SortFilterService>();

            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}