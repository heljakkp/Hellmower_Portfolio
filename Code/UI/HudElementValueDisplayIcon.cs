using Godot;

namespace Hellmower.Ui
{
    public partial class HudElementValueDisplayIcon : HudElementValueDisplay
    {
        private TextureRect _icon;
        private Sprite2D _animatableIcon;
        private AnimationPlayer _iconAnimator;
        private string[] _animationKeys;

        /// <summary>
        /// The title of the counter display. For example: "Score".
        /// </summary>
        public Texture2D Icon { get => _icon.Texture; set => _icon.Texture = value; }

        public override void _Ready()
        {
            base._Ready();
            _icon = GetNodeOrNull<TextureRect>("Icon");
            _animatableIcon = _icon.GetNodeOrNull<Sprite2D>("GrowableIcon");
            _iconAnimator = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");

            _animatableIcon.SetTexture(_icon.Texture);
            // Position the sprite 2D over the texture rect, compensate for different pivot point.
            _animatableIcon.GlobalPosition = _icon.GlobalPosition + Icon.GetSize() / 2;
            _animatableIcon.Hide();

            GD.Print(_icon.Position, _icon.GlobalPosition, _icon.Size);
            GD.Print(_animatableIcon.Position, _animatableIcon.GlobalPosition);

            if (_iconAnimator != null)
            {
                _animationKeys = _iconAnimator.GetAnimationList();
            }
        }

        public void PlayIconAnimation(StringName animation)
        {
            // TODO: Check if animation name is valid.
            _iconAnimator.Play(animation);
        }
    }
}
