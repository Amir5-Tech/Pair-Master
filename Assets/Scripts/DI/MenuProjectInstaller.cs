using CardMatch.Interfaces;
using CardMatch.Managers;
using Interfaces;
using Zenject;

namespace CardMatch.DI
{
    public class MenuProjectInstaller : MonoInstaller<MenuProjectInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ISceneTransitionManager>().To<SceneTransitionManager>().AsSingle().NonLazy();
            Container.Bind<IProgressionManager>().To<ProgressionManager>().AsSingle().NonLazy();
            Container.Bind<ISaveManager>().To<SaveManager>().AsSingle();
            Container.Bind<IOrientationManager>().To<OrientationManager>().AsSingle().NonLazy();
        }
    }
}