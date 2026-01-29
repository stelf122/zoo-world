using UnityEngine;
using ZooWorld.Features.Animals;

namespace ZooWorld.Features.Factory
{
    public interface IAnimalFactory
    {
        Animal Create(AnimalConfig config, Vector3 position);
    }
}