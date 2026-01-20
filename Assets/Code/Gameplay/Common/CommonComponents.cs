using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;

namespace Code.Gameplay.Common
{
  public struct Id : IComponent { public int Value; }
  public struct WorldPosition : IComponent { public Vector3 Value; }
  public struct TransformComponent : IComponent { public Transform Value; }
  public struct NavMeshAgentComponent : IComponent { public NavMeshAgent Value; }
}