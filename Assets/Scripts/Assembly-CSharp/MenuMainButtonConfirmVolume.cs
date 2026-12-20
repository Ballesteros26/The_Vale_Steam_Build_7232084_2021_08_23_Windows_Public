using TMPro;
using UnityEngine;

public class MenuMainButtonConfirmVolume : MenuMainButtonConfirm
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _volume = 1f;

	[SerializeField]
	private TMP_Text _text;

	public override void Submit()
	{
		SoundManager.MasterVolume = _volume;
		base.Submit();
	}

	private void OnEnable()
	{
		if (SoundManager.MasterVolume == _volume)
		{
			_text.fontStyle = FontStyles.Bold;
		}
		else
		{
			_text.fontStyle = FontStyles.Normal;
		}
	}
}
