using Code.Infrastructure.ViewDirectory;
using Scellecs.Morpeh;

namespace Code.Common
{
  public struct View : IComponent { public IEntityView Value; }
  public struct ViewPath : IComponent { public string Value; }
  public struct ViewPrefab : IComponent { public EntityBehaviour Value; }
}