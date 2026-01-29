using ZooWorld.Features.Animals;

namespace ZooWorld.Signals
{
    public class AnimalEatenSignal
    {
        public readonly Animal Eater;
        
        public AnimalEatenSignal(Animal eater)
        {
            Eater = eater;
        }
    }
}