using UnityEngine;

public class Uncle : BaseEnemy
{
	[Header("React Audio")]
	[SerializeField]
	private SoundEvent _reactPraise;

	[SerializeField]
	private SoundEvent _reactMissed;

	[SerializeField]
	private SoundEvent _reactTooEarly;

	[SerializeField]
	private SoundEvent _reactTooLate;

	[SerializeField]
	private SoundEvent _reactRaiseShield;

	[SerializeField]
	private SoundEvent _reactRaiseShieldNarrator;

	private bool _uncleHit;

	private bool _uncleBlocked;

	private bool _playerSwinging;

	public int TutorialHitCount { get; set; }

	public bool AllowPraise { get; set; }

	public bool AllowMissReact { get; set; }

	public bool AllowTooEarly { get; set; }

	public bool AllowTooLate { get; set; }

	public void SetComboPickerChance(float chance)
	{
		comboPickerChance = chance;
	}

	public void SetGuardBreakReducation(float reduction)
	{
		_guardBreakReduction = reduction;
	}

	public void SetTauntChance(float chance)
	{
		tauntChance = chance;
	}

	protected override void CharacterStart()
	{
		base.CharacterStart();
		AllowPraise = true;
		AllowMissReact = true;
		AllowTooEarly = true;
		AllowTooLate = true;
	}

	protected override void CharacterUpdate()
	{
		base.CharacterUpdate();
		bool swinging = PlayerManager.Player.PlayerWeapon.Swinging;
		if (!_playerSwinging & swinging)
		{
			_uncleHit = false;
		}
		else if (_playerSwinging && !swinging && base.Behaviour == eBehaviour.PracticeSwing && !_uncleHit && !_uncleBlocked)
		{
			PlayMissReact();
		}
		_playerSwinging = swinging;
	}

	protected override void NotifyDamaged(int damage, bool criticalHit, bool heavyAttack)
	{
		base.NotifyDamaged(damage, criticalHit, heavyAttack);
		_uncleHit = true;
		if (base.Behaviour == eBehaviour.PracticeSwing)
		{
			PlayPraise();
			TutorialHitCount--;
		}
		if (base.Behaviour == eBehaviour.PracticeTiming)
		{
			if (GetPreAttack())
			{
				TutorialHitCount--;
				PlayPraise();
			}
			if (GetSwinging())
			{
				PlayTooLateHit();
			}
		}
		if (base.Behaviour == eBehaviour.PracticeBlock || base.Behaviour == eBehaviour.PracticeCounter)
		{
			if (GetPreAttack())
			{
				PlayRaiseShield();
			}
			else if (GetBlocked())
			{
				TutorialHitCount--;
				PlayPraise();
			}
		}
		if ((base.Behaviour == eBehaviour.PracticeHeavyAttackStanding || base.Behaviour == eBehaviour.PracticeHeavyAttackMoving) && heavyAttack)
		{
			TutorialHitCount--;
			PlayPraise();
		}
		if (base.Behaviour == eBehaviour.PracticeGuardBreak && base.HitTimer != base.HitReactTime)
		{
			TutorialHitCount--;
		}
		if (base.Behaviour == eBehaviour.Combat)
		{
			if (GetSwinging())
			{
				PlayTooLateHit();
				return;
			}
			TutorialHitCount--;
			PlayPraise();
		}
	}

	public override void NotifyBlocked()
	{
		base.NotifyBlocked();
		_uncleBlocked = true;
		if (base.Behaviour == eBehaviour.PracticeSwing)
		{
			PlayPraise();
			TutorialHitCount--;
		}
		if (base.Behaviour == eBehaviour.PracticeTiming || base.Behaviour == eBehaviour.Combat)
		{
			PlayTooEarlyHit();
		}
	}

	public override void NotifyBlockedOpponent()
	{
		base.NotifyBlockedOpponent();
		if (base.Behaviour == eBehaviour.PracticeBlock || base.Behaviour == eBehaviour.PracticeGuardBreakBlock)
		{
			TutorialHitCount--;
			PlayPraise();
		}
	}

	public override void NotifyHitOpponent()
	{
		base.NotifyHitOpponent();
		if (base.Behaviour == eBehaviour.PracticeBlock || base.Behaviour == eBehaviour.PracticeGuardBreak)
		{
			PlayRaiseShield();
		}
	}

	private void PlayTooLateHit()
	{
		if (AllowTooLate && !SoundManager.IsSoundPlaying(_reactTooLate, GetInstanceID()))
		{
			SoundManager.PlaySound(_reactTooLate, GetInstanceID(), Head);
		}
	}

	private void PlayTooEarlyHit()
	{
		if (AllowTooEarly && !SoundManager.IsSoundPlaying(_reactTooEarly, GetInstanceID()))
		{
			SoundManager.PlaySound(_reactTooEarly, GetInstanceID(), Head);
		}
	}

	private void PlayPraise()
	{
		if (AllowPraise && !SoundManager.IsSoundPlaying(_reactPraise, GetInstanceID()))
		{
			SoundManager.PlaySound(_reactPraise, GetInstanceID(), Head);
		}
	}

	private void PlayRaiseShield()
	{
		if (!SoundManager.IsSoundPlaying(_reactRaiseShield, GetInstanceID()) && !SoundManager.IsSoundPlaying(_reactRaiseShieldNarrator, GetInstanceID()))
		{
			SoundManager.PlaySound(_reactRaiseShield, GetInstanceID(), Head);
			SoundManager.PlaySound(_reactRaiseShieldNarrator, GetInstanceID(), PlayerManager.Player.Head);
		}
	}

	private void PlayMissReact()
	{
		if (AllowMissReact && !SoundManager.IsSoundPlaying(_reactMissed, GetInstanceID()))
		{
			SoundManager.PlaySound(_reactMissed, GetInstanceID(), Head);
		}
	}
}
