using System.Collections;

public abstract class MenuItemAudioChain : MenuListItem
{
	private SoundEvent _currentAudio;

	protected abstract SoundEvent[] GetAudioChain();

	public override void Selected()
	{
		StartCoroutine(PlayAudioChain());
	}

	public override void Deselected()
	{
		StopAllCoroutines();
		SoundManager.StopSound(_currentAudio, GetInstanceID());
		SoundManager.StopSound(base.SubmitAudio, GetInstanceID());
	}

	private IEnumerator PlayAudioChain()
	{
		SoundEvent[] audioChain = GetAudioChain();
		SoundEvent[] array = audioChain;
		foreach (SoundEvent soundEvent in array)
		{
			if ((bool)soundEvent)
			{
				_currentAudio = soundEvent;
				SoundManager.PlaySound(_currentAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
				while (SoundManager.IsSoundPlaying(_currentAudio, GetInstanceID()))
				{
					yield return null;
				}
			}
		}
		if ((bool)base.SubmitAudio)
		{
			SoundManager.PlaySound(base.SubmitAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}
}
