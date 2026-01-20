using Code.Common;
using Code.Gameplay.Common;
using Code.Infrastructure.ViewDirectory.Factory;
using Scellecs.Morpeh;

namespace Code.Infrastructure.ViewDirectory.Systems
{
  public class BindEntityViewFromPathSystem : ISystem
  {
    private readonly IEntityViewFactory _entityViewFactory;

    private Filter _filter;

    public World World { get; set; }

    public BindEntityViewFromPathSystem(IEntityViewFactory entityViewFactory, World world)
    {
      _entityViewFactory = entityViewFactory;
      World = world;
    }

    public void OnAwake()
    {
      _filter = World.Filter
        .With<ViewPath>()
        .With<WorldPosition>()
        .Without<View>()
        .Build();
    }

    public void OnUpdate(float deltaTime)
    {
      foreach (var entity in _filter)
      {
        var position = World.GetStash<WorldPosition>().Get(entity).Value;
        _entityViewFactory.CreateViewForEntity(entity, at: position);
      }
    }

    public void Dispose()
    {
      _filter?.Dispose();
    }
  }
}