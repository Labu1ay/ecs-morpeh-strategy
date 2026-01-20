using Code.Gameplay.Features.Hero.Systems;
using Code.Infrastructure.Systems;
using Scellecs.Morpeh;

namespace Code.Gameplay.Features.Hero
{
  public static class HeroFeature
  {
    public static void AddHeroSystems(this SystemsGroup systemsGroup, ISystemFactory systemFactory)
    {
      systemsGroup.AddSystem(systemFactory.Create<InitializeHeroSystem>());
      systemsGroup.AddSystem(systemFactory.Create<SetHeroDestinationByInputSystem>());
    }
  }
}