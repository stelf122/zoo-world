namespace ZooWorld.Signals
{
    public class DeathCounterUpdatedSignal
    {
        public readonly int DeadPrey;
        public readonly int DeadPredators;

        public DeathCounterUpdatedSignal(int deadPrey, int deadPredators)
        {
            DeadPrey = deadPrey;
            DeadPredators = deadPredators;
        }
    }
}