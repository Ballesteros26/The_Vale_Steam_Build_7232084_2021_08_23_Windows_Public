using UnityEngine;

public class EventPlayHeroSound : BaseEventLogic
{
	private enum HeroSounds
	{
		DrawMeleeWeapon = 0,
		SheathMeleeWeapon = 1,
		FastPreAttack = 2,
		SlowPreAttack = 3,
		TurnBase = 4,
		RunBase = 5,
		WalkBase = 6,
		LightWalkBase = 7
	}

	[SerializeField]
	private HeroSounds _heroSound;

	[SerializeField]
	private bool _waitTillSoundFinished;

	private SoundEvent _heroSoundEvent;

	protected override void EventStart()
	{
		base.EventStart();
		_heroSoundEvent = null;
		Transform t = null;
		if (_heroSound == HeroSounds.DrawMeleeWeapon)
		{
			_heroSoundEvent = PlayerManager.Player.WeaponStats.draw;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Body);
		}
		else if (_heroSound == HeroSounds.SheathMeleeWeapon)
		{
			_heroSoundEvent = PlayerManager.Player.WeaponStats.sheath;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Body);
		}
		else if (_heroSound == HeroSounds.FastPreAttack)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.fastPreAttack;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Body);
		}
		else if (_heroSound == HeroSounds.SlowPreAttack)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.slowPreAttack;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Body);
		}
		else if (_heroSound == HeroSounds.TurnBase)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.TurnBase;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Feet);
		}
		else if (_heroSound == HeroSounds.RunBase)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.RunBase;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Feet);
		}
		else if (_heroSound == HeroSounds.WalkBase)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.WalkBase;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Feet);
		}
		else if (_heroSound == HeroSounds.LightWalkBase)
		{
			_heroSoundEvent = PlayerManager.Player.ArmourSet.lightWalkBase;
			t = PlayerManager.Player.SoundSource(Player.eSoundSources.Feet);
		}
		SoundManager.PlaySound(_heroSoundEvent, GetInstanceID(), t);
		if (!_waitTillSoundFinished)
		{
			eventManager.EventComplete();
		}
	}

	protected override void EventUpdate()
	{
		if (!SoundManager.IsSoundPlaying(_heroSoundEvent, GetInstanceID()))
		{
			eventManager.EventComplete();
		}
	}
}
