using ZooWorld.Features.Animals;

namespace ZooWorld.Signals
{
    public class AnimalDiedSignal
    {
        public readonly FoodChainRole FoodChainRole;
        
        public AnimalDiedSignal(FoodChainRole foodChainRole)
        {
            FoodChainRole = foodChainRole;
        }
    }
}