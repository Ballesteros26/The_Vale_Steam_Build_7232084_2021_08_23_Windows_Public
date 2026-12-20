using System;
using UnityEngine;

[Serializable]
public class Sequence
{
	public SoundEvent soundEvent;

	public GameObject sourceOfEvent;

	public Player.eSoundSources sourceOverride;

	public float postDelay;

	public bool overrideSequence;

	public float overrideSequenceTime;

	public void PlaySound(int gameObjectID)
	{
		if (sourceOverride == Player.eSoundSources.None)
		{
			if ((bool)sourceOfEvent)
			{
				SoundManager.PlaySound(soundEvent, gameObjectID, sourceOfEvent.transform, stopOnLoad: true, getDuration: true);
			}
			else
			{
				Debug.LogError("Source Override is none and no Source Of Event reference: " + soundEvent);
			}
		}
		else
		{
			SoundManager.PlaySound(soundEvent, gameObjectID, PlayerManager.Player.SoundSource(sourceOverride), stopOnLoad: true, getDuration: true);
		}
	}
}
