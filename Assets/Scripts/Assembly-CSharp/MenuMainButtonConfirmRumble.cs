using TMPro;
using UnityEngine;

public class MenuMainButtonConfirmRumble : MenuMainButtonConfirm
{
	[SerializeField]
	private bool _useRumble = true;

	[SerializeField]
	private TMP_Text _text;

	public override void Submit()
	{
		InputManager.UseRumble = _useRumble;
		base.Submit();
	}

	private void OnEnable()
	{
		if (InputManager.UseRumble == _useRumble)
		{
			_text.fontStyle = FontStyles.Bold;
		}
		else
		{
			_text.fontStyle = FontStyles.Normal;
		}
	}
}
