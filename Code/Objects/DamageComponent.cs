// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).

using Godot;

/// <summary>
/// Any Area2D in group Damager and having this script will be able to destroy either the player or an enemy containing
/// a Hitbox Area2D. The purpose of this script is to mainly control the particle effects attached to the lawnmower.
/// </summary>
public partial class DamageComponent : Node2D
{
	public Area2D DamageArea { get; private set; } = null;
	
	[Export] public GpuParticles2D DamageParticles;
	private bool _hasParticlePlayer;

	public override void _Ready()
	{
		if ((DamageArea = GetNode<Area2D>("DamageArea")) == null)
		{
			GD.PrintErr("DamageComponent: No DamageArea found!");
		}

		if (DamageParticles != null)
		{
			_hasParticlePlayer = true;
		}
		
	}

	public void RunParticles()
	{
		if (_hasParticlePlayer)
		{
			DamageParticles.Emitting = true;
		}
	}
}
