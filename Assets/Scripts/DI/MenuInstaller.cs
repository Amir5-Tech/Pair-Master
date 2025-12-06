using CardMatch.Interfaces;
using CardMatch.Managers;
using Interfaces;
using UnityEngine;
using Zenject;

namespace CardMatch.DI
{
    [CreateAssetMenu(fileName = "MenuInstaller", menuName = "Installers/MenuInstaller",order = 0)]
    public class MenuInstaller: ScriptableObjectInstaller<MenuInstaller>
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