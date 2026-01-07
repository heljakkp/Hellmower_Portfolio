using Godot;

namespace Hellmower.Ui
{
    public abstract partial class HudElementValueDisplay : Control
    {
        private Label _valueLabel;

        /// <summary>
        /// The value of the counter. For example: "100".
        /// </summary>
        public string Value { get => _valueLabel.Text; set => _valueLabel.Text = value; }

        public override void _Ready()
        {
            _valueLabel = GetNodeOrNull<Label>("Value");
        }
    }
}
