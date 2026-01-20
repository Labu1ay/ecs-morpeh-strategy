using Code.Common;
using Code.Gameplay.Common;
using Code.Infrastructure.Identifiers;
using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Factory
{
  public class HeroFactory : IHeroFactory
  {
    private const string PlayerPath = "Player";
    
    private readonly IIdentifierService _identifiers;
    private readonly World _world;

    public HeroFactory(IIdentifierService identifiers, World world)
    {
      _identifiers = identifiers;
      _world = world;
    }
    
    public Entity CreateHero(Vector3 at)
    {
      Entity entity = _world.CreateEntity();
      _world.GetStash<Id>().Set(entity, new Id { Value = _identifiers.Next() });
      _world.GetStash<ViewPath>().Set(entity, new ViewPath { Value = PlayerPath });
      _world.GetStash<WorldPosition>().Set(entity, new WorldPosition { Value = at });
      _world.GetStash<HeroTag>().Add(entity);
      
      return entity;
    }
  }
}