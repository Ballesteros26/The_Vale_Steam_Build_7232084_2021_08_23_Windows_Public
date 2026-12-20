using UnityEngine;

public class MenuMainButtonPause : MenuMainButton
{
	private enum PauseState
	{
		Resume = 0,
		Quit = 1
	}

	[SerializeField]
	private PauseState _pauseState;

	public override void Submit()
	{
		if (_pauseState == PauseState.Resume)
		{
			MenuPause.CloseMenu();
		}
		else if (_pauseState == PauseState.Quit)
		{
			MenuPause.CloseMenu();
			GameManager.LoadMainMenu();
		}
	}
}
