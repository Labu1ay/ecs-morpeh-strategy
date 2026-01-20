using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Factory
{
  public interface IHeroFactory
  {
    Entity CreateHero(Vector3 at);
  }
}