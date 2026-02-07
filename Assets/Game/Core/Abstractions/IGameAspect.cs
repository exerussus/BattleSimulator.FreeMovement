using App.Models.DI;
using Game.Libraries;
using Leopotam.EcsLite;

namespace Game.Core.Abstractions
{
    /// <summary> Аспект - это ядро, или стартер фичи. Аспекты автоматически попадают в DI, так что их можно инжектить в других аспектах, или системах. </summary>
    public interface IGameAspect
    {
        /// <summary> Срабатывает на этапе регистрации даты инициализации. На этом этапе можно сформировать конфиги игры. </summary>
        /// <param name="initData"> Информация о сессии со всеми настройками. Тут даолжна храниться вся стартовая информация, настройки и т.д. </param>
        /// <param name="container"> Контейнер для возможности получения референсов, или для провайда новых объектов. </param>
        public virtual void OnInitializeData(InitData initData, DependenciesContainer container) {}
        
        /// <summary> Срабатывает ПЕРЕД инжектом в системы и аспекты. Может быть полезен для провайда. </summary>
        /// <param name="container"> Контейнер для возможности получения референсов, или для провайда новых объектов. </param>
        public virtual void PreInject(DependenciesContainer container) {}
        
        /// <summary> Срабатывает ПЕРЕД инициализацией мира. Может быть полезен для подписок на события и т.д. </summary>
        /// <param name="container"> Контейнер для возможности получения референсов, или для провайда новых объектов. </param>
        public virtual void PreInit(DependenciesContainer container) {}
        
        /// <summary> Основной этап инициализации аспекта. Тут нужно регистрировать системы и инициализировать объекты.
        /// Все поля с атрибутом [Inject] к этому этапу готовы к использованию. </summary>
        /// <param name="world">ECS мир, который будет проинициализирован после этого метода.</param>
        /// <param name="systems">Системы, регистрируемые аспектами на данном этапе.</param>
        /// <param name="container"> Контейнер для возможности получения референсов, или для провайда новых объектов. </param>
        public virtual void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container) {}
        
        /// <summary> Срабатывает на уничтожении мира. Полезен для освобождения ресурсов, отписок и т.д. </summary>
        public virtual void Destroy() {}
        public virtual void OnDrawGizmos() {}
    }
}