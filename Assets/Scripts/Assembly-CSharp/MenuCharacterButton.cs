using UnityEngine;

public class MenuCharacterButton : MenuMainButton
{
	private enum Button
	{
		Resume = 0
	}

	[SerializeField]
	private Button _button;

	public override void Submit()
	{
		if (_button == Button.Resume)
		{
			MenuCharacter.CloseMenu();
		}
	}
}
