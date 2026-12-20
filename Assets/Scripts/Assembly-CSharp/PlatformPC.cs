public abstract class PlatformPC : Platform
{
	public override bool ShouldPollForControllerLoss()
	{
		return false;
	}

	public override void CheckForEngagement()
	{
		CheckForXInputEngagement();
	}

	public static void CheckForXInputEngagement()
	{
		if (InputManager.MenuKeyboardEngage.triggered)
		{
			GameManager.ActiveUser = 1;
			GameManager.InputMode = GameManager.InputModes.Keyboard;
		}
		else if (InputManager.MenuControllerEngage.triggered)
		{
			GameManager.ActiveUser = 1;
			GameManager.InputMode = GameManager.InputModes.Controller;
		}
	}
}
