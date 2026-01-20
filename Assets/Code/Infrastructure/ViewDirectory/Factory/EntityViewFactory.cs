using Code.Common;
using Code.Infrastructure.AssetManager;
using Scellecs.Morpeh;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.ViewDirectory.Factory
{
  public class EntityViewFactory : IEntityViewFactory
  {
    private readonly IAssetProvider _assetProvider;
    private readonly IInstantiator _instantiator;
    private readonly World _world;

    public EntityViewFactory(IAssetProvider assetProvider, IInstantiator instantiator, World world)
    {
      _assetProvider = assetProvider;
      _instantiator = instantiator;
      _world = world;
    }
    
    public EntityBehaviour CreateViewForEntity(Entity entity, Vector3 at)
    {
      var path = _world.GetStash<ViewPath>().Get(entity).Value;
      
      EntityBehaviour viewPrefab = _assetProvider.LoadAsset<EntityBehaviour>(path);
      EntityBehaviour view = _instantiator.InstantiatePrefabForComponent<EntityBehaviour>(
        viewPrefab,
        position: at, 
        rotation: Quaternion.identity,
        parentTransform: null);
      
      view.SetEntity(entity);
      
      return view;
    }
    
    public EntityBehaviour CreateViewForEntityFromPrefab(Entity entity, Vector3 at)
    {
      var viewPrefab = _world.GetStash<ViewPrefab>().Get(entity).Value;
      
      EntityBehaviour view = _instantiator.InstantiatePrefabForComponent<EntityBehaviour>(
        viewPrefab,
        position: at,
        rotation: Quaternion.identity,
        parentTransform: null);
      
      view.SetEntity(entity);
      
      return view;
    }
  }
}