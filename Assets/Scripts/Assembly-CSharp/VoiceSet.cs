using UnityEngine;

public class VoiceSet : ScriptableObject
{
	public SoundEvent hitReact;

	public SoundEvent critReact;

	public SoundEvent rangedReact;

	public SoundEvent death;

	[Header("Enemy")]
	public SoundEvent unawareIdle;

	public SoundEvent noise;

	public SoundEvent search;

	public SoundEvent found;

	public SoundEvent discover;

	public SoundEvent breathingIdle;

	public SoundEvent injuredBreathingIdle;

	public SoundEvent runningBreathingIdle;

	public SoundEvent preAttack;

	public SoundEvent preComboAttack;

	public SoundEvent preSideSwipeAttack;

	public SoundEvent counterAttack;

	public SoundEvent taunt;

	public SoundEvent charge;

	public float chargeAudioLength;

	public SoundEvent chargeThrow;

	public float chargeThrowAudioLength;

	[Header("Player")]
	public SoundEvent boundaryHit;

	public SoundEvent exhausted;

	[EnumArray(typeof(Player.eEffort))]
	public SoundEvent[] effort;

	public SoundEvent heavyWindup;

	public SoundEvent heavyAttack;

	[EnumArray(typeof(MagicStats.Tiers))]
	public SoundEvent[] fireSwordActivate;

	[EnumArray(typeof(MagicStats.Tiers))]
	public SoundEvent[] fireWallActivate;
}
