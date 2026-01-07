// State machine
// Original implementation: Sami Kojo (TAMK Games Academy)
// Link to license: https://github.com/samikojo-tuni/GArkanoid-2025/blob/694a68a982f4a646301fd6027d69f3065173b6a8/LICENSE
// Link to source: https://github.com/samikojo-tuni/GArkanoid-2025/commit/0b939254879e6d727b9beeb75407aa0f528d8a7a#diff-f7ff0d2383d4a039feecc0d6240c238b309fb0d9540d1f4098a1d954f45fd7ec

using System.Collections.Generic;
using Godot;
using Hellmower.States.Ui;

namespace Hellmower
{
    public partial class UiManager : CanvasLayer
    {
        private readonly List<UiState> _uiStates =
        [
            new UiStateGameOver(),
            new UiStateHud(),
            new UiStateMainMenu(),
            new UiStateOptionsMenu(),
            new UiStatePauseMenu(),
            new UiStateWin(),
        ];
        private Stack<UiState> _loadedUiStates = new() { };

        public UiState CurrentUiState => _loadedUiStates.Count > 0 ? _loadedUiStates.Peek() : null;

        public bool TransitionTo(UiType nextUiType)
        {
            if (CurrentUiState == null)
            {
                GD.PrintErr("Warning: No state is currently active");
            }

            // Catch illegal transition and halt.
            if (CurrentUiState != null && !CurrentUiState.CanTransitionTo(nextUiType))
            {
                GD.PrintErr($"Illegal transition: {CurrentUiState.UiType} -> {nextUiType}");
                return false;
            }

            var nextState = GetUiState(nextUiType);
            if (nextState == null)
            {
                GD.PrintErr($"No such state {nextUiType}");
                return false;
            }

            var previousState = CurrentUiState;
            var keepPreviousLoaded = nextState.IsAdditive;

            if (!keepPreviousLoaded && CurrentUiState != null)
            {
                _loadedUiStates.Pop();
            }

            // Exit the previous state if applicable.
            if (previousState != null)
            {
                previousState.Exit();
            }

            if (CurrentUiState != nextState)
            {
                if (CurrentUiState != null && !nextState.IsAdditive)
                {
                    _loadedUiStates.Clear();
                }

                _loadedUiStates.Push(nextState);
            }

            nextState.Enter();
            return true;
        }

        public bool TransitionToPrevious()
        {
            if (_loadedUiStates.Count < 2)
            {
                GD.PrintErr("No previous state to transition to");
                return false;
            }

            var activeState = _loadedUiStates.Pop();
            activeState.Exit();
            CurrentUiState.Enter();
            return true;
        }

        private UiState GetUiState(UiType uiType)
        {
            foreach (var uiState in _uiStates)
            {
                if (uiState.UiType == uiType)
                {
                    return uiState;
                }
            }

            return null;
        }
    }
}
