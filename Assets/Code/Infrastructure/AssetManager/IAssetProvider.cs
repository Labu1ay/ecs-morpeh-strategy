using UnityEngine;

namespace Code.Infrastructure.AssetManager
{
  public interface IAssetProvider
  {
    GameObject LoadAsset(string path);
    T LoadAsset<T>(string path) where T : Component;
  }
}