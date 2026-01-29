using Zenject;
using ZooWorld.Common;
using ZooWorld.Features.Animals;
using ZooWorld.Features.Combat;

namespace ZooWorld.Features.Factory
{
    public class CombatFactory
    {
        private readonly SignalBus _signalBus;
        private readonly IRandomService _randomService;

        public CombatFactory(SignalBus signalBus, IRandomService randomService)
        {
            _signalBus = signalBus;
            _randomService = randomService;
        }

        public ICombatBehaviour Create(FoodChainRole foodChainRole)
        {
            return foodChainRole == FoodChainRole.Predator
                ? new PredatorCombat(_signalBus, _randomService)
                : new PreyCombat(_signalBus);
        }
    }
}