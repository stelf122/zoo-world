using UnityEngine;

namespace ZooWorld.Features.Spawning
{
    public interface ISpawnArea
    {
        Vector3 GetSpawnPoint();
    }
}