using Zenject;
using ZooWorld.Features.Animals;
using ZooWorld.Signals;

namespace ZooWorld.Features.Combat
{
    public class PreyCombat : ICombatBehaviour
    {
        private readonly SignalBus _signalBus;
        
        public PreyCombat(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void OnCollide(Animal self, Animal other)
        {
            if (other == null || other == self)
            {
                return;
            }

            if (other.FoodChainRole == FoodChainRole.Predator)
            {
                self.Die();
                _signalBus.Fire(new AnimalEatenSignal(other));
            }

            // prey vs prey => do nothing, physics handles bounce
        }
    }
}