using UnityEngine;
using Zenject;
using ZooWorld.Features.Combat;
using ZooWorld.Features.Movement;
using ZooWorld.Signals;

namespace ZooWorld.Features.Animals
{
    public class Animal : MonoBehaviour
    {
        public Rigidbody Rigidbody => _rigidbody;
        public FoodChainRole FoodChainRole => _foodChainRole;
        
        [SerializeField]
        private Rigidbody _rigidbody;
        
        private SignalBus _signalBus;
        private FoodChainRole _foodChainRole;
        private IMovementBehaviour _movementBehaviour;
        private ICombatBehaviour _combatBehaviour;
        private bool _isDead;

        [Inject]
        private void InjectDependencies(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public void Initialize(FoodChainRole foodChainRole, 
            IMovementBehaviour movementBehaviour, 
            ICombatBehaviour combatBehaviour)
        {
            _foodChainRole = foodChainRole;
            _movementBehaviour = movementBehaviour;
            _combatBehaviour = combatBehaviour;
        }

        private void FixedUpdate()
        {
            _movementBehaviour.Tick(Time.fixedDeltaTime);
            RotateTowardsMovement();
        }

        private void RotateTowardsMovement()
        {
            if (_rigidbody.linearVelocity.sqrMagnitude > 0.001f)
            {
                Vector3 dir = _rigidbody.linearVelocity;
                dir.y = 0f;
                transform.forward = dir.normalized;
            }
        }

        public void SetMoveDirection(Vector3 moveDirection)
        {
            _movementBehaviour.SetMoveDirection(moveDirection);
        }

        public void Die()
        {
            if (_isDead)
            {
                return;
            }
            
            _isDead = true;
            _signalBus.Fire(new AnimalDiedSignal(_foodChainRole));
            Destroy(gameObject);
        }

        private void OnCollisionEnter(Collision collision)
        {
            var other = collision.collider.GetComponent<Animal>();
            
            if (other == null)
            {
                return;
            }

            _combatBehaviour.OnCollide(this, other);
        }
    }
}