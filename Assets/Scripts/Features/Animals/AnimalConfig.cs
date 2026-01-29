using UnityEngine;
using ZooWorld.Features.Combat;
using ZooWorld.Features.Movement;

namespace ZooWorld.Features.Animals
{
    [CreateAssetMenu(menuName = "ZooWorld/Animals/AnimalConfig")]
    public class AnimalConfig : ScriptableObject
    {
        public GameObject AnimalPrefab => _animalPrefab;
        public FoodChainRole FoodChainRole => _foodChainRole;
        public MovementConfig MovementConfig => _movementConfig;
        
        [SerializeField]
        private GameObject _animalPrefab;
        [SerializeField]
        private FoodChainRole _foodChainRole;
        [SerializeField]
        private MovementConfig _movementConfig;
    }
}