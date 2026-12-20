using System;
using UnityEngine;

[Serializable]
public class AnimalSoundSet : ScriptableObject
{
	public SoundEvent idle;

	public SoundEvent move;

	public SoundEvent hitReact;

	public SoundEvent death;

	public SoundEvent alerted;

	public SoundEvent runOff;

	public SoundEvent arrowHit;
}
