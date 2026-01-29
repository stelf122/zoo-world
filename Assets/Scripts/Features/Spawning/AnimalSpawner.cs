using UnityEngine;
using Zenject;
using ZooWorld.Common;
using ZooWorld.Features.Animals;
using ZooWorld.Features.Factory;

namespace ZooWorld.Features.Spawning
{
    public class AnimalSpawner : MonoBehaviour, IInitializable, ITickable
    {
        private IRandomService _randomService;
        private ISpawnArea _spawnArea;
        private IAnimalFactory _animalFactory;

        [SerializeField]
        private AnimalConfig[] _animalsToSpawn;
        [SerializeField]
        private float _spawnIntervalMinSeconds;
        [SerializeField]
        private float _spawnIntervalMaxSeconds;

        private float _timer;
        private float _nextSpawnTime;
        
        [Inject]
        private void InjectDependencies(IRandomService randomService, ISpawnArea spawnArea, IAnimalFactory animalFactory)
        {
            _randomService = randomService;
            _spawnArea = spawnArea;
            _animalFactory = animalFactory;
        }

        public void Initialize()
        {
            _nextSpawnTime = _randomService.Range(_spawnIntervalMinSeconds, _spawnIntervalMaxSeconds);
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            
            if (_timer < _nextSpawnTime)
            {
                return;
            }

            _timer = 0f;
            _nextSpawnTime = _randomService.Range(_spawnIntervalMinSeconds, _spawnIntervalMaxSeconds);
            
            var animalConfig = _animalsToSpawn[_randomService.Range(0, _animalsToSpawn.Length)];
            var position = _spawnArea.GetSpawnPoint();
            
            _animalFactory.Create(animalConfig, position);
        }
    }
}