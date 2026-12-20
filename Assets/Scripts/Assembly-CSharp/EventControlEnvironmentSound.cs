using UnityEngine;

public class EventControlEnvironmentSound : BaseEventLogic
{
	private enum eControl
	{
		Play = 0,
		Stop = 1
	}

	[SerializeField]
	private EnvironmentSound _sound;

	[SerializeField]
	private EnvironmentSound[] _sounds = new EnvironmentSound[0];

	[SerializeField]
	private eControl _control;

	[SerializeField]
	private float _fadeTime;

	protected override void EventStart()
	{
		base.EventStart();
		if (_control == eControl.Play)
		{
			if ((bool)_sound)
			{
				_sound.PlaySound(_fadeTime);
			}
			for (int i = 0; i < _sounds.Length; i++)
			{
				_sounds[i].PlaySound(_fadeTime);
			}
		}
		else if (_control == eControl.Stop)
		{
			if ((bool)_sound)
			{
				_sound.StopSound(_fadeTime);
			}
			for (int j = 0; j < _sounds.Length; j++)
			{
				_sounds[j].StopSound(_fadeTime);
			}
		}
		eventManager.EventComplete();
	}
}
