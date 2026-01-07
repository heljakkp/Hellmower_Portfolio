// Reference materials:
// Changing controls in-game: https://forum.godotengine.org/t/changing-the-controls-in-game/20464/3
// Save & Load: https://forum.godotengine.org/t/how-to-serialize-input-map/20329/3

using Godot;
using System;

public partial class InputReadTest : Control
{
    private Button _btnStartListening;
    private RichTextLabel _outputTextField;
    private bool _isListening = false;
    private const string InputName = "input_bind_test_action";

    public override void _Ready()
    {
        _btnStartListening = GetNode<Button>("Button");
        _outputTextField = GetNode<RichTextLabel>("Output");

        _btnStartListening.Pressed += StartListening;

        InputMap.AddAction(InputName);
    }

    public override void _Input(InputEvent inputEvent)
    {
        bool shouldListen = inputEvent is InputEventMouseButton || inputEvent is InputEventJoypadButton
                                                                || inputEvent is InputEventKey;
        if (_isListening && shouldListen)
        {
            var oldBinds = InputMap.ActionGetEvents(InputName);
            var oldBindName = "";
            if (oldBinds.Count > 0)
            {
                oldBindName = oldBinds[0].AsText();
            }

            // Remove old binds and add new bind.
            InputMap.ActionEraseEvents(InputName);
            InputMap.ActionAddEvent(InputName, inputEvent);

            var newBinds = InputMap.ActionGetEvents(InputName);
            var newBindName = newBinds[0].AsText();

            _outputTextField.Text =
                $"Changed bind for {InputName}: {oldBindName} --> {newBindName}";

            _btnStartListening.Text = newBindName;

            _isListening = false;
        }
    }

    private void StartListening()
    {
        _isListening = true;
        _outputTextField.Text = "Listening...";
    }

    private void ResetBinds()
    {
        InputMap.LoadFromProjectSettings();
    }

    private void LoadBinds()
    {
        InputEvent inputEvent = new InputEventAction();
        //inputEvent.Set("device", );
    }
}
