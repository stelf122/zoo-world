using ZooWorld.Features.Animals;

namespace ZooWorld.Features.Combat
{
    public interface ICombatBehaviour
    {
        void OnCollide(Animal self, Animal other);
    }
}