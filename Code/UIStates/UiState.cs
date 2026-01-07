// Original implementation: Sami Kojo (TAMK Games Academy)
// Link to license: https://github.com/samikojo-tuni/GArkanoid-2025/blob/694a68a982f4a646301fd6027d69f3065173b6a8/LICENSE
// Link to source: https://github.com/samikojo-tuni/GArkanoid-2025/blob/694a68a982f4a646301fd6027d69f3065173b6a8/Code/GameStates/GameStateBase.cs

using System.Collections.Generic;
using Godot;

namespace Hellmower.States.Ui
{
    public enum UiType
    {
        None = 0,
        Hud,
        Pause,
        Options,
        MainMenu,
        GameOver,
        Win,
    }

    public abstract class UiState
    {
        public abstract UiType UiType { get; }
        public abstract string ScenePath { get; }
        public virtual bool IsAdditive => false;

        private List<UiType> _targetUiTypes = new();
        private Control _scene = null;
        private PackedScene _sceneResource = null;

        protected UiState()
        {
            _sceneResource = GD.Load<PackedScene>(ScenePath);
        }

        protected void AddTargetUi(UiType uiType)
        {
            if (!_targetUiTypes.Contains(uiType))
            {
                _targetUiTypes.Add(uiType);
            }
        }

        protected bool RemoveTargetUi(UiType uiType)
        {
            return _targetUiTypes.Remove(uiType);
        }

        public bool CanTransitionTo(UiType targetUiType)
        {
            return _targetUiTypes.Contains(targetUiType);
        }

        public virtual void Enter(bool forceLoad = false)
        {
            if (forceLoad || _scene == null)
            {
                if (_scene != null)
                {
                    _scene.QueueFree();
                }

                if (_sceneResource == null)
                {
                    GD.PrintErr($"There's no scene in the path {ScenePath}");
                    return;
                }

                _scene = _sceneResource.Instantiate<Control>();
                GameManager.Instance.UiManager.CallDeferred(Node.MethodName.AddChild, _scene);
            }
        }

        public virtual void Exit(bool keepLoaded = false)
        {
            if (!keepLoaded && _scene != null)
            {
                _scene.QueueFree();
                _scene = null;
            }
        }
    }
}
