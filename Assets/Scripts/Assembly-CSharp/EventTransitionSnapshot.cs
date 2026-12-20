using UnityEngine;
using UnityEngine.Audio;

public class EventTransitionSnapshot : BaseEventLogic
{
	[SerializeField]
	private AudioMixerSnapshot _snapShot;

	[SerializeField]
	private float _duration = 1f;

	protected override void EventStart()
	{
		_snapShot.TransitionTo(_duration);
		eventManager.EventComplete();
	}
}
