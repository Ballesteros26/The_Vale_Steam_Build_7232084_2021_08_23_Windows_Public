using UnityEngine;

public class MenuMainButtonConfirmKeyboard : MenuMainButtonConfirm
{
	[SerializeField]
	private bool _keyboardEngaged;

	public override void Submit()
	{
		base.Submit();
		GameManager.InputMode = (_keyboardEngaged ? GameManager.InputModes.Keyboard : GameManager.InputModes.Controller);
	}
}
