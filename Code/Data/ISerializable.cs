using Godot;
using Godot.Collections;

namespace Hellmower.Data
{
    /// <summary>
    /// Provides an interface for serializing and deserializing <see cref="GodotObject"/>s
    /// to and from <see cref="Godot.Collections.Dictionary"/> instances.
    /// </summary>
    /// <typeparam name="T">Type of the serializable class, must inherit
    ///     GodotObject.</typeparam>
    public interface ISerializable<T>
        where T : GodotObject
    {
        /// <summary>
        /// Deserializes a <see cref="Godot.Collections.Dictionary"/> into an
        /// instance of type T.
        /// </summary>
        public static abstract T Deserialize(Dictionary data);

        /// <summary>
        /// Serializes an instance of type T into a
        /// <see cref="Godot.Collections.Dictionary"/>.
        /// </summary>
        public Dictionary Serialize();
    }
}
