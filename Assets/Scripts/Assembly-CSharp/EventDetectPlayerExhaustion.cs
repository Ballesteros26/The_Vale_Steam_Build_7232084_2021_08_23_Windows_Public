using UnityEngine;

public class EventDetectPlayerExhaustion : BaseEventLogic
{
	[Header("Timers")]
	[SerializeField]
	private float _promptTime = 4f;

	private float _promptTimer;

	[SerializeField]
	private float _swingCooldownTime = 5f;

	private float _swingCooldownTimer;

	[Header("Prompts")]
	[SerializeField]
	private SoundEvent _swingPrompt;

	[SerializeField]
	private SoundEvent _keepSwingingPrompt;

	[SerializeField]
	private Transform _promptLocation;

	protected override void EventStart()
	{
		base.EventStart();
		_promptTimer = 0f;
	}

	protected override void EventUpdate()
	{
		_promptTimer += Time.deltaTime;
		if (PlayerManager.Player.PlayerWeapon.Swinging)
		{
			_swingCooldownTimer = _swingCooldownTime;
		}
		else
		{
			_swingCooldownTimer = Mathf.Max(0f, _swingCooldownTimer - Time.deltaTime);
		}
		if (_promptTimer >= _promptTime)
		{
			if (_swingCooldownTimer > 0f)
			{
				SoundManager.PlaySound(_keepSwingingPrompt, GetInstanceID(), _promptLocation);
			}
			else
			{
				SoundManager.PlaySound(_swingPrompt, GetInstanceID(), _promptLocation);
			}
			_promptTimer = 0f;
		}
		if (PlayerManager.Player.Exhausted)
		{
			eventManager.EventComplete();
		}
	}
}
