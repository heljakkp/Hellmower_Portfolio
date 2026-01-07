using Godot;
using System.Collections.Generic;


namespace Hellmower.PhysicsTools
{
    /// <summary>
    /// Utility class containing helper methods to handle Godot physics.
    /// </summary>
    public static class PhysicsUtils
    {
        /// <summary>
        /// Returns all Area2D and CollisionShape2D colliders from the node and all it's child nodes.
        /// </summary>
        /// <param name="root">The root node from where to start parsing colliders</param>
        /// <param name="coll">Optional, passing existing List will add colliders to it.</param>
        /// <returns>All CollisionShape2D and Area2D colliders in the node tree as a List.</returns>
        public static List<Node> Get2DColliders(Node root, List<Node> coll = null)
        {
            List<Node> colliders = new();
            if (coll != null)
            {
                colliders = coll;
            }

            if (root is CollisionShape2D)
            {
                colliders.Add(root);
                //GD.Print("Added collider " + root.Name);
            }

            if (root is Area2D)
            {
                colliders.Add(root);
                //GD.Print("Added collider " + root.Name);
            }

            foreach (Node child in root.GetChildren())
            {
                Get2DColliders(child, colliders);
            }

            return colliders;
        }

        public static void Disable2DColliders(List<Node> colliders)
        {
            foreach (var collider in colliders)
            {
                switch (collider)
                {
                    case CollisionShape2D shape2D:
                    {
                        //GD.Print("Disabling collisionShape2D " + shape2D.Name);
                        var coll = shape2D;
                        coll.SetDeferred("disabled", true);
                        break;
                    }
                    case Area2D area2D:
                    {
                        //GD.Print("Disabling area2D " + area2D.Name);
                        var coll = area2D;
                        coll.SetDeferred("monitorable", false);
                        coll.SetDeferred("monitoring", false);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Iterate through node tree and for each CharacterBody2D sets PhysicsProcess to false and collision layers and
        /// masks to 0. For each RigidBody2D set Freeze to true and collision layers and masks to 0.
        /// </summary>
        /// <param name="root"></param>
        public static void Disable2DPhysics(Node root)
        {
            switch (root)
            {
                case CharacterBody2D body:
                    //GD.Print("Disabling characterBody2D " + body.Name);
                    body.SetPhysicsProcess(false);
                    body.CollisionLayer = 0;
                    body.CollisionMask = 0;
                    break;
                case RigidBody2D rb:
                    //GD.Print("Disabling rigidBody2D " + rb.Name);
                    rb.SetDeferred("freeze", true);
                    
                    rb.CollisionLayer = 0;
                    rb.CollisionMask = 0;
                    break;
            }

            foreach (Node child in root.GetChildren())
                Disable2DPhysics(child);
        }
    }
}