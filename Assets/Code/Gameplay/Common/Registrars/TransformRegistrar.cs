using System;
using Code.Infrastructure.ViewDirectory.Registrars;
using Scellecs.Morpeh;
using Zenject;

namespace Code.Gameplay.Common.Registrars
{
  public class TransformRegistrar : EntityComponentRegistrar
  {
    private World _world;
    private Stash<TransformComponent> _transformComponentStash;

    [Inject]
    private void Construct(World world)
    {
      _world = world;
    }

    private void Start()
    {
      _transformComponentStash = _world.GetStash<TransformComponent>();
    }

    public override void RegisterComponents() => 
      _transformComponentStash.Set(Entity, new TransformComponent { Value = transform });

    public override void UnregisterComponents()
    {
      if(_transformComponentStash.Has(Entity))
        _transformComponentStash.Remove(Entity);
    }

    private void OnDestroy()
    {
      _transformComponentStash?.Dispose();
    }
  }
}