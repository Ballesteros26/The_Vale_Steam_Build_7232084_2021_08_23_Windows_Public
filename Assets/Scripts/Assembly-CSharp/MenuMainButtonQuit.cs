using UnityEngine;

public class MenuMainButtonQuit : MenuMainButton
{
	public override void Submit()
	{
		Application.Quit();
	}
}
