using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
	public SoundEvent soundEvent;

	public Player.eSoundSources soundOverride;

	public Transform soundSource;

	public Transform Source
	{
		get
		{
			if (soundOverride == Player.eSoundSources.None)
			{
				return soundSource;
			}
			return PlayerManager.Player.SoundSource(soundOverride);
		}
	}

	public void PlayLine(int id)
	{
		SoundManager.PlaySound(soundEvent, id, Source);
	}

	public void StopLine(int id)
	{
		SoundManager.StopSound(soundEvent, id);
	}

	public bool IsLinePlaying(int id)
	{
		return SoundManager.IsSoundPlaying(soundEvent, id);
	}
}
