using Code.Common;
using Code.Infrastructure.ViewDirectory.Registrars;
using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Infrastructure.ViewDirectory
{
  public class EntityBehaviour: MonoBehaviour, IEntityView
  {
    private World _world;
    private Entity _entity;
    public Entity Entity => _entity;

    public void SetEntity(Entity entity)
    {
      _entity = entity;
      _world = _entity.GetWorld();
      
      _world.GetStash<View>().Add(entity, new View() { Value = this });

      foreach (IEntityComponentRegistrar registrar in GetComponentsInChildren<IEntityComponentRegistrar>()) 
        registrar.RegisterComponents();
    }

    public void ReleaseEntity()
    {
      foreach (IEntityComponentRegistrar registrar in GetComponentsInChildren<IEntityComponentRegistrar>()) 
        registrar.UnregisterComponents();
      
      if(_world.IsDisposed == false) 
        _world.RemoveEntity(_entity);
    }
  }
}