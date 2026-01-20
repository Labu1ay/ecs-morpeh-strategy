using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Infrastructure.ViewDirectory
{
  public abstract class EntityDependant : MonoBehaviour
  {
    public EntityBehaviour EntityView;
    
    public Entity Entity => EntityView != null ? EntityView.Entity : default;

    private void Awake()
    {
      if (!EntityView) 
        EntityView = GetComponent<EntityBehaviour>();
    }
  }
}