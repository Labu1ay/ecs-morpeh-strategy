using System;
using Code.Gameplay.Features.Hero;
using Code.Gameplay.Input;
using Code.Infrastructure.Systems;
using Code.Infrastructure.ViewDirectory;
using Scellecs.Morpeh;
using UniRx;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure
{
  public class EcsStartup : MonoBehaviour
  {
    private ISystemFactory _systemFactory;
    private World _world;
    
    private SystemsGroup _systemsGroup;

    private IDisposable _disposable;

    [Inject]
    private void Construct(ISystemFactory systemFactory, World world)
    {
      _systemFactory = systemFactory;
      _world = world;
    }

    private void Awake()
    {
      _systemsGroup = _world.CreateSystemsGroup();

      _systemsGroup.AddInputSystems(_systemFactory);
      _systemsGroup.AddBindViewSystems(_systemFactory);
      _systemsGroup.AddHeroSystems(_systemFactory);
      _systemsGroup.Initialize();
      
    }

    private void Start()
    {
      _disposable = Observable.EveryUpdate().Subscribe(_ => _systemsGroup.Update(Time.deltaTime));
    }

    private void OnDestroy()
    {
      _disposable?.Dispose();
      
      _systemsGroup?.Dispose();
      _world?.Dispose();
      _world = null;
    }
  }
}