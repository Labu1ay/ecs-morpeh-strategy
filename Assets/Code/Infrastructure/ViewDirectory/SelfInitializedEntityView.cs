using Code.Gameplay.Common;
using Code.Infrastructure.Identifiers;
using Scellecs.Morpeh;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.ViewDirectory
{
  public class SelfInitializedEntityView : MonoBehaviour
  {
    private IIdentifierService _identifiers;
    private World _world;
    
    public EntityBehaviour EntityBehaviour;

    [Inject]
    private void Construct(IIdentifierService identifiers, World world)
    {
      _identifiers = identifiers;
      _world = world;
    }

    private void Awake()
    {
      Entity entity = _world.CreateEntity();
      _world.GetStash<Id>().Set(entity, new Id {Value = _identifiers.Next()});
      
      EntityBehaviour.SetEntity(entity);
    }
  }
}