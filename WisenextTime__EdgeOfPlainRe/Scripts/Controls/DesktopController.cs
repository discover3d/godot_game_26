using Godot;

namespace EdgeOfPlain.Scripts.Controls;

[GlobalClass]
public partial class DesktopController : Controller
{
	public (bool Left, bool Middle, bool Right) MouseButtonPressed;
	public override void _Input(InputEvent @event)
	{
		switch (@event)
		{
			case InputEventMouseButton button:
				switch (button.ButtonIndex)
				{
					case MouseButton.Left:
						MouseButtonPressed.Left = button.Pressed;
						break;
					case MouseButton.Middle:
						MouseButtonPressed.Middle = button.Pressed;
						break;
					case MouseButton.Right:
						MouseButtonPressed.Right = button.Pressed;
						break;
				}
				break;
			case InputEventMouseMotion motion:
				if(!MouseButtonPressed.Right)return;
				EmitSignal(Controller.SignalName.MoveCamera, motion.Relative);
				break;
		}
	}
}