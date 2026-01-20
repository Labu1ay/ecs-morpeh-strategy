using Code.Gameplay.Common;
using Code.Gameplay.Input;
using Scellecs.Morpeh;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Systems
{
  public class SetHeroDestinationByInputSystem : ISystem
  {
    public World World { get; set; }
    
    private Filter _inputFilter;
    private Filter _heroFilter;
    private Stash<NavMeshAgentComponent> _navMeshAgentComponentStash;

    private Camera _camera;

    public SetHeroDestinationByInputSystem(World world)
    {
      World = world;
    }

    public void OnAwake()
    {
      _camera = Camera.main;
      
      _inputFilter = World.Filter
        .With<InputTag>()
        .With<RightMouseDownHandlerTag>().Build();
      
      _heroFilter = World.Filter
        .With<HeroTag>()
        .With<WorldPosition>()
        .With<NavMeshAgentComponent>().Build();
      
      _navMeshAgentComponentStash = World.GetStash<NavMeshAgentComponent>();
    }

    public void OnUpdate(float deltaTime)
    {
      foreach (var inputEntity in _inputFilter)
      foreach (var heroEntity in _heroFilter)
      {
        ref var navMeshAgent = ref _navMeshAgentComponentStash.Get(heroEntity);
        
        var ray = _camera.ScreenPointToRay(UnityEngine.Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit)) 
          navMeshAgent.Value.SetDestination(hit.point);
      }
    }

    public void Dispose()
    {
      _inputFilter?.Dispose();
      _heroFilter?.Dispose();
      _navMeshAgentComponentStash?.Dispose();
    }
  }
}