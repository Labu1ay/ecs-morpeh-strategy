using Code.Gameplay.Features.Hero.Factory;
using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Systems
{
  public class InitializeHeroSystem : ISystem
  {
    private readonly IHeroFactory _heroFactory;
    public World World { get; set; }

    public InitializeHeroSystem(IHeroFactory heroFactory)
    {
      _heroFactory = heroFactory;
    }

    public void OnAwake()
    {
      _heroFactory.CreateHero(Vector3.zero);
    }
    
    public void OnUpdate(float deltaTime) { }

    public void Dispose() { }
  }
}