using System;
using UnityEngine;
using Zenject;
using ZooWorld.Features.Animals;
using ZooWorld.Signals;

namespace ZooWorld.Features.Stats
{
    public class DeathCountersService : IDeathCountersService, IInitializable, IDisposable
    {
        private SignalBus _signalBus;

        private int _deadPrey;
        private int _deadPredators;

        [Inject]
        private void InjectDependencies(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void Initialize()
        {
            _signalBus.Subscribe<AnimalDiedSignal>(OnAnimalDied);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<AnimalDiedSignal>(OnAnimalDied);
        }

        private void OnAnimalDied(AnimalDiedSignal signal)
        {
            switch (signal.FoodChainRole)
            {
                case FoodChainRole.Prey:
                    _deadPrey++;
                    break;
                case FoodChainRole.Predator:
                    _deadPredators++;
                    break;
                default:
                    Debug.LogError($"Can't count death for {signal.FoodChainRole} food chain role");
                    return;
            }
            
            _signalBus.Fire(new DeathCounterUpdatedSignal(_deadPrey, _deadPredators));
        }
    }
}