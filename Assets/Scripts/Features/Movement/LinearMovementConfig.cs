using UnityEngine;

namespace ZooWorld.Features.Movement
{
    [CreateAssetMenu(menuName = "ZooWorld/Movement/LinearMovementConfig")]
    public class LinearMovementConfig : MovementConfig
    {
        public float DistancePerSecond => _distancePerSecond;
        
        [SerializeField]
        private float _distancePerSecond;
    }
}