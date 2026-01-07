using Godot;
using System;

namespace Hellmower.Ui
{
    public partial class HudElementValueDisplayText : HudElementValueDisplay
    {
        private Label _titleLabel;

        /// <summary>
        /// The title of the counter display. For example: "Score".
        /// </summary>
        public string Title { get => _titleLabel.Text; set => _titleLabel.Text = value; }

        public override void _Ready()
        {
            base._Ready();
            _titleLabel = GetNodeOrNull<Label>("Title");
        }
    }
}
