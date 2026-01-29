using UnityEngine;

namespace ZooWorld.Features.Movement
{
    public interface IMovementBehaviour
    {
        void Tick(float deltaTime);
        void SetMoveDirection(Vector3 moveDirection);
    }
}