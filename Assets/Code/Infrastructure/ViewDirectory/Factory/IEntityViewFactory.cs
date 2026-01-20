using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Infrastructure.ViewDirectory.Factory
{
  public interface IEntityViewFactory
  {
    EntityBehaviour CreateViewForEntity(Entity entity, Vector3 at);
    EntityBehaviour CreateViewForEntityFromPrefab(Entity entity, Vector3 at);
  }
}