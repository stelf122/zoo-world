using TMPro;
using UnityEngine;
using Zenject;
using ZooWorld.Features.Animals;
using ZooWorld.Signals;

namespace ZooWorld.UI
{
    public class TastyLabel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _label;
        [SerializeField]
        private float _showSeconds = 0.7f;

        private SignalBus _signalBus;
        private Animal _animal;
        private float _timer;

        [Inject]
        private void InjectDependencies(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void Awake()
        {
            _animal = GetComponentInParent<Animal>();
            _label.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<AnimalEatenSignal>(OnEaten);
        }

        private void OnDisable()
        {
            _signalBus.Unsubscribe<AnimalEatenSignal>(OnEaten);
        }

        private void Update()
        {
            if (_timer <= 0f)
            {
                return;
            }
            
            _timer -= Time.deltaTime;
            
            if (_timer <= 0f)
            {
                _label.gameObject.SetActive(false);
            }
        }

        private void OnEaten(AnimalEatenSignal signal)
        {
            if (signal.Eater != _animal)
            {
                return;
            }

            _label.text = "Tasty!";
            _label.gameObject.SetActive(true);
            _timer = _showSeconds;
        }
    }
}