using Code.Infrastructure.ViewDirectory.Registrars;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Code.Gameplay.Common.Registrars
{
  public class NavMeshAgentRegistrar : EntityComponentRegistrar
  {
    private World _world;

    [SerializeField] private NavMeshAgent _navMeshAgent;
    
    private Stash<NavMeshAgentComponent> _navMeshAgentComponentStash;
    

    [Inject]
    private void Construct(World world)
    {
      _world = world;
    }

    private void Start()
    {
      _navMeshAgentComponentStash = _world.GetStash<NavMeshAgentComponent>();
    }

    public override void RegisterComponents() => 
      _navMeshAgentComponentStash.Set(Entity, new NavMeshAgentComponent { Value = _navMeshAgent });

    public override void UnregisterComponents()
    {
      if(_navMeshAgentComponentStash.Has(Entity))
        _navMeshAgentComponentStash.Remove(Entity);
    }

    private void OnDestroy()
    {
      _navMeshAgentComponentStash?.Dispose();
    }
  }
}