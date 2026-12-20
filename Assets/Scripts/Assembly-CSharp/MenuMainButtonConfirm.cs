using System.Collections;
using UnityEngine;

public class MenuMainButtonConfirm : MenuMainButton
{
	[SerializeField]
	private SoundEvent _confirmSoundPrompt;

	[SerializeField]
	private MenuList _menuList;

	[SerializeField]
	private bool _saveGame = true;

	public override void Submit()
	{
		base.Submit();
		StartCoroutine(ProcessConfirm());
	}

	private IEnumerator ProcessConfirm()
	{
		_menuList.DisableMenu();
		if (_saveGame)
		{
			PlatformManager.SaveGame();
		}
		if ((bool)_confirmSoundPrompt)
		{
			SoundManager.PlaySound(_confirmSoundPrompt, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			while (SoundManager.IsSoundPlaying(_confirmSoundPrompt, GetInstanceID()))
			{
				yield return null;
			}
		}
		_menuList.SwitchToLastMenu();
	}
}
