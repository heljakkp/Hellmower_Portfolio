// © 2025 Pekka Heljakka (pekka.heljakka@tuni.fi)
// License: MIT License (detailed in project readme).
using Godot;

/// <summary>
/// A simple tool script for the ground segments (terrain). When saving the scene, this tool updates the
/// collider to match the polygon. 
/// </summary>

[Tool]

public partial class GroundSegment : StaticBody2D
{
    private Polygon2D _polygon2D;
    public override void _Ready()
    {
        base._Ready();
        _polygon2D = GetNode<Polygon2D>("Polygon2D");

    }
    
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationEditorPreSave)
        {
            UpdateCollider();
        }
    }

    private void UpdateCollider()
    {
        GD.Print("Update collider polygon");
        var collider = GetNode<CollisionPolygon2D>("CollisionPolygon2D");
        if (collider != null)
        {
            collider.Polygon = _polygon2D.Polygon;
        }
    }
}