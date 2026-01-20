using Code.Gameplay.Input.Service;
using Scellecs.Morpeh;

namespace Code.Gameplay.Input.Systems
{
  public class EmitInputSystem : ISystem
  {
    private IInputService _inputService;

    public World World { get; set; }
    
    private Filter _filter;
    private Stash<RightMouseDownHandlerTag> _rightMouseDownHandlerTagStash;

    public EmitInputSystem(IInputService inputService, World world)
    {
      _inputService = inputService;
      World = world;
    }

    public void OnAwake()
    {
      _filter = World.Filter.With<InputTag>().Build();
      _rightMouseDownHandlerTagStash = World.GetStash<RightMouseDownHandlerTag>();
    }

    public void OnUpdate(float deltaTime)
    {
      foreach (var entity in _filter)
      {
        if (_inputService.GetRightMouseButtonDown())
        {
          _rightMouseDownHandlerTagStash.Add(entity);
        }
        else
        {
          if(_rightMouseDownHandlerTagStash.Has(entity))
            _rightMouseDownHandlerTagStash.Remove(entity);
        }
      }
    }

    public void Dispose()
    {
      _filter?.Dispose();
      _rightMouseDownHandlerTagStash?.Dispose();
    }
  }
}