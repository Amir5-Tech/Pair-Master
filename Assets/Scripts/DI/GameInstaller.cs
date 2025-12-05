using CardMatch.Core.SO;
using CardMatch.Factories;
using CardMatch.Interfaces;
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
            Container.Bind<GameObject>().WithId("CardPrefab").FromInstance(cardPrefab).AsSingle();
            Container.Bind<ICardFactory>().To<CardFactory>().AsSingle();
        }
    }
}
