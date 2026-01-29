using UnityEngine;
using Zenject;
using ZooWorld.Common;

namespace ZooWorld.Features.Spawning
{
    public class BoxSpawnArea : MonoBehaviour, ISpawnArea
    {
        [SerializeField]
        private float _fixedPositionY;
        [SerializeField]
        private Collider _area;
        
        private IRandomService _randomService;

        [Inject]
        private void InjectDependencies(IRandomService randomService)
        {
            _randomService = randomService;
        }
        
        public Vector3 GetSpawnPoint()
        {
            Bounds areaBounds = _area.bounds;

            return new Vector3(
                _randomService.Range(areaBounds.min.x, areaBounds.max.x),
                _fixedPositionY,
                _randomService.Range(areaBounds.min.z, areaBounds.max.z)
            );
        }
    }
}