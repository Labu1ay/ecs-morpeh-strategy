using Code.Gameplay.Features.Hero.Factory;
using Code.Gameplay.Input.Service;
using Code.Infrastructure.AssetManager;
using Code.Infrastructure.Identifiers;
using Code.Infrastructure.Systems;
using Code.Infrastructure.ViewDirectory.Factory;
using Scellecs.Morpeh;
using Zenject;

namespace Code.Infrastructure.Installers
{
  public class BootstrapInstaller : MonoInstaller
  {
    public override void InstallBindings()
    {
      BindEntityWorlds();
      BindInputService();
      BindInfrastructureServices();
      BindAssetManagementServices();
      BindGameplayFactories();
      BindSystemFactory();
    }

    private void BindGameplayFactories()
    {
      Container.Bind<IEntityViewFactory>().To<EntityViewFactory>().AsSingle();
      Container.Bind<IHeroFactory>().To<HeroFactory>().AsSingle();
    }

    private void BindInfrastructureServices()
    {
      Container.BindInterfacesTo<BootstrapInstaller>().FromInstance(this).AsSingle();
      Container.Bind<IIdentifierService>().To<IdentifierService>().AsSingle();
    }

    private void BindAssetManagementServices()
    {
      Container.Bind<IAssetProvider>().To<AssetProvider>().AsSingle();
    }
    
    private void BindInputService()
    {
      Container.Bind<IInputService>().To<StandaloneInputService>().AsSingle();
    }
    
    private void BindSystemFactory() => 
      Container.Bind<ISystemFactory>().To<SystemFactory>().AsSingle();

    private void BindEntityWorlds()
    {
      var world = World.Create();
      Container.Bind<World>().FromInstance(world).AsSingle();
    }
  }
}