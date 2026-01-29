using UnityEngine;
using Zenject;
using ZooWorld.Features.Animals;

namespace ZooWorld.Features.Factory
{
    public class AnimalFactory : IAnimalFactory
    {
        private DiContainer _container;
        private MovementFactory _movementFactory;
        private CombatFactory _combatFactory;

        [Inject]
        private void InjectDependencies(DiContainer container, MovementFactory movementFactory, CombatFactory combatFactory)
        {
            _container = container;
            _movementFactory = movementFactory;
            _combatFactory = combatFactory;
        }
        
        public Animal Create(AnimalConfig config, Vector3 position)
        {
            var instance = _container.InstantiatePrefab(config.AnimalPrefab, position, Quaternion.identity, null);
            var animal = instance.GetComponent<Animal>();

            var movementBehaviour = _movementFactory.Create(config.MovementConfig, animal.Rigidbody);
            var combatBehaviour = _combatFactory.Create(config.FoodChainRole);
            
            animal.Initialize(config.FoodChainRole, movementBehaviour, combatBehaviour);
            
            return animal;
        }
    }
}