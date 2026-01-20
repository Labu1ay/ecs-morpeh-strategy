using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Infrastructure.ViewDirectory
{
  public interface IEntityView
  {
    Entity Entity { get; }
    void SetEntity(Entity entity);
    void ReleaseEntity();
    GameObject gameObject { get; }
  }
}