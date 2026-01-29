using UnityEngine;
using Zenject;
using ZooWorld.Features.Camera;
using ZooWorld.Features.Factory;
using ZooWorld.Features.Spawning;
using ZooWorld.Features.Stats;
using ZooWorld.UI;

namespace ZooWorld.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField]
        private AnimalSpawner _animalSpawner;
        [SerializeField]
        private BoxSpawnArea _spawnArea;
        [SerializeField]
        private Camera _mainCamera;
        [SerializeField] 
        private DeathCountersView _deathCountersView;
        
        public override void InstallBindings()
        {
            Container.BindInstance(_mainCamera).AsSingle();
            Container.Bind<ICameraBounds>().To<TopDownCameraBounds>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<DeathCountersService>().AsSingle();
            Container.BindInterfacesAndSelfTo<AnimalFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<MovementFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<CombatFactory>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<AnimalSpawner>().FromInstance(_animalSpawner);
            Container.BindInterfacesAndSelfTo<ISpawnArea>().FromInstance(_spawnArea);
            
            Container.BindInstance(_deathCountersView).AsSingle();
        }
    }
}