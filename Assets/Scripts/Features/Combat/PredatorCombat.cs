using Zenject;
using ZooWorld.Common;
using ZooWorld.Features.Animals;
using ZooWorld.Signals;

namespace ZooWorld.Features.Combat
{
    public class PredatorCombat : ICombatBehaviour
    {
        private readonly SignalBus _signalBus;
        private readonly IRandomService _randomService;

        public PredatorCombat(SignalBus signalBus, IRandomService randomService)
        {
            _signalBus = signalBus;
            _randomService = randomService;
        }

        public void OnCollide(Animal self, Animal other)
        {
            if (other == null || other == self)
            {
                return;
            }

            // Making one side authoritative to avoid double-processing,
            // only the animal with smaller InstanceID resolves the interaction
            int selfInstanceId = self.GetInstanceID();
            int otherInstanceId = other.GetInstanceID();
            
            if (selfInstanceId > otherInstanceId)
            {
                return;
            }

            if (other.FoodChainRole == FoodChainRole.Prey)
            {
                Eat(self, other);
                return;
            }

            if (other.FoodChainRole == FoodChainRole.Predator)
            {
                ResolvePredatorDuel(self, other);
            }
        }

        private void Eat(Animal eater, Animal victim)
        {
            victim.Die();
            _signalBus.Fire(new AnimalEatenSignal(eater));
        }

        private void ResolvePredatorDuel(Animal predator1, Animal predator2)
        {
            bool predator1Wins = _randomService.Range(0, 2) == 0;
            
            var winner = predator1Wins ? predator1 : predator2;
            var loser  = predator1Wins ? predator2 : predator1;

            loser.Die();
            _signalBus.Fire(new AnimalEatenSignal(winner));
        }
    }
}