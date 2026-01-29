using TMPro;
using UnityEngine;
using Zenject;
using ZooWorld.Signals;

namespace ZooWorld.UI
{
    public class DeathCountersView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _preyText;
        [SerializeField]
        private TMP_Text _predatorText;

        private SignalBus _signalBus;

        [Inject]
        private void InjectDependencies(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<DeathCounterUpdatedSignal>(OnDeathCounterUpdated);
        }

        private void OnDisable()
        {
            _signalBus.Unsubscribe<DeathCounterUpdatedSignal>(OnDeathCounterUpdated);
        }

        private void OnDeathCounterUpdated(DeathCounterUpdatedSignal signal)
        {
            _preyText.text = $"Dead prey: {signal.DeadPrey}";
            _predatorText.text = $"Dead predators: {signal.DeadPredators}";
        }
    }
}