using Scellecs.Morpeh;

namespace Code.Gameplay.Input.Systems
{
  public class InitializeInputSystem : ISystem
  {
    public World World { get; set; }

    public InitializeInputSystem(World world)
    {
      World = world;
    }

    public void OnAwake()
    {
      var entity = World.CreateEntity();
      World.GetStash<InputTag>().Add(entity);
    }

    public void OnUpdate(float deltaTime) { }

    public void Dispose() { }
  }
}