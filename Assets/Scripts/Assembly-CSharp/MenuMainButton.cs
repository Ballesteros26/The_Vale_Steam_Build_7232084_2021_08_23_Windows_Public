using System.Collections;
using UnityEngine;

public class MenuMainButton : MenuListItem
{
	[SerializeField]
	private SoundEvent _soundPrompt;

	public override bool CanSubmit()
	{
		return true;
	}

	public override void Selected()
	{
		StartCoroutine(PlayPrompt());
	}

	public override void Deselected()
	{
		StopAllCoroutines();
		SoundManager.StopSound(_soundPrompt, GetInstanceID());
		SoundManager.StopSound(base.SubmitAudio, GetInstanceID());
	}

	private IEnumerator PlayPrompt()
	{
		if ((bool)_soundPrompt)
		{
			SoundManager.PlaySound(_soundPrompt, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			while (SoundManager.IsSoundPlaying(_soundPrompt, GetInstanceID()))
			{
				yield return null;
			}
		}
		if ((bool)base.SubmitAudio)
		{
			SoundManager.PlaySound(base.SubmitAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}
}
