using Godot;

namespace EdgeOfPlain.Scripts.Controls;

[GlobalClass]
public abstract partial class Controller : Control
{
	[Signal] public delegate void MoveCameraEventHandler(Vector2 velocity);
}