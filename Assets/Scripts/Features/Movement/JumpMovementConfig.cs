using UnityEngine;

namespace ZooWorld.Features.Movement
{
    [CreateAssetMenu(menuName = "ZooWorld/Movement/JumpMovementConfig")]
    public class JumpMovementConfig : MovementConfig
    {
        public float JumpFrequencySeconds => _jumpFrequencySeconds;
        public float JumpDistance => _jumpDistance;
        public float JumpDuration => _jumpDuration;
        
        [SerializeField]
        private float _jumpFrequencySeconds;
        [SerializeField]
        private float _jumpDistance;
        [SerializeField]
        private float _jumpDuration;
    }
}