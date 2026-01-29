using Zenject;
using ZooWorld.Common;
using ZooWorld.Signals;

namespace ZooWorld.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);

            Container.DeclareSignal<AnimalDiedSignal>();
            Container.DeclareSignal<AnimalEatenSignal>();
            Container.DeclareSignal<DeathCounterUpdatedSignal>();

            Container.Bind<IRandomService>().To<RandomService>().AsSingle();
        }
    }
}