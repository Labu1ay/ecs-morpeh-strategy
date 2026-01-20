using Code.Gameplay.Input.Systems;
using Code.Infrastructure.Systems;
using Scellecs.Morpeh;

namespace Code.Gameplay.Input
{
  public static class InputFeature
  {
    public static void AddInputSystems(this SystemsGroup systemsGroup, ISystemFactory systemFactory)
    {
      systemsGroup.AddSystem(systemFactory.Create<InitializeInputSystem>());
      systemsGroup.AddSystem(systemFactory.Create<EmitInputSystem>());
    }
  }
}