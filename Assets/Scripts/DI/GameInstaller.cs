using CardMatch.Controllers;
using CardMatch.Core.SO;
using CardMatch.Factories;
using CardMatch.Interfaces;
using CardMatch.Managers;
using CardMatch.Services;
using Interfaces;
using Zenject;
using UnityEngine;
namespace CardMatch.DI
{
    [CreateAssetMenu(fileName = "GameInstaller", menuName = "Installers/GameInstaller", order = 0)]
    public class GameInstaller : ScriptableObjectInstaller<GameInstaller>
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private GameObject cardPrefab;

        public override void InstallBindings()
        {
            Container.Bind<GameConfig>().FromInstance(gameConfig).AsSingle();
            Container.Bind<IGameManager>().To<GameManager>().AsSingle().NonLazy();
            Container.Bind<IBoardManager>().To<BoardManager>().AsSingle();
            Container.Bind<ISaveManager>().To<SaveManager>().AsSingle();
            Container.Bind<IScoreManager>().To<ScoreManager>().AsSingle();
            Container.Bind<IProgressionManager>().To<ProgressionManager>().AsSingle().NonLazy();
            Container.Bind<ISceneTransitionManager>().To<SceneTransitionManager>().AsSingle().NonLazy();
            Container.Bind<IOrientationManager>().To<OrientationManager>().AsSingle().NonLazy();
            Container.Bind<IBoardGenerator>().To<BoardGenerator>().AsSingle();
            Container.Bind<IMatchValidator>().To<MatchValidator>().AsSingle();
            Container.Bind<CameraController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<GameObject>().WithId("CardPrefab").FromInstance(cardPrefab).AsSingle();
            Container.Bind<ICardFactory>().To<CardFactory>().AsSingle();
        }
    }
}
