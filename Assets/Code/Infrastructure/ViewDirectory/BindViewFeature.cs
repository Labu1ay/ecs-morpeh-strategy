using Code.Infrastructure.Systems;
using Code.Infrastructure.ViewDirectory.Systems;
using Scellecs.Morpeh;

namespace Code.Infrastructure.ViewDirectory
{
  public static class BindViewFeature
  {
    public static void AddBindViewSystems(this SystemsGroup systemsGroup, ISystemFactory systemFactory)
    {
      systemsGroup.AddSystem(systemFactory.Create<BindEntityViewFromPathSystem>());
      systemsGroup.AddSystem(systemFactory.Create<BindEntityViewFromPrefabSystem>());
    }
  }
}