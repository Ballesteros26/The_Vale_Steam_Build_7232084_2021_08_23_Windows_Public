using UnityEngine;

public class EventControlRepeatingSound : BaseEventLogic
{
	private enum eControl
	{
		StartAgain = 0,
		StopAfterFinish = 1,
		StopImmediately = 2
	}

	[SerializeField]
	private RepeatingSound _sound;

	[SerializeField]
	private eControl _control;

	[SerializeField]
	private bool _waitTillSoundFinished = true;

	protected override void EventStart()
	{
		base.EventStart();
		if (_control == eControl.StartAgain)
		{
			_sound.StartSoundAgain();
		}
		else if (_control == eControl.StopAfterFinish)
		{
			_sound.StopSoundAfterFinish();
		}
		else if (_control == eControl.StopImmediately)
		{
			_sound.StopSoundImmediately();
		}
	}

	protected override void EventUpdate()
	{
		base.EventUpdate();
		if (_control == eControl.StopAfterFinish && _waitTillSoundFinished)
		{
			if (!_sound.IsSoundPlaying())
			{
				eventManager.EventComplete();
			}
		}
		else
		{
			eventManager.EventComplete();
		}
	}
}
