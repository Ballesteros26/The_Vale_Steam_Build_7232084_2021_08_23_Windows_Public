using UnityEngine;

public class EventStoryFlagAudioSequencer : EventAudioSequencer
{
	[SerializeField]
	private StoryFlag _storyFlag;

	[SerializeField]
	private bool _playCondition = true;

	protected override void EventStart()
	{
		if (_storyFlag.Value == _playCondition)
		{
			base.EventStart();
		}
		else
		{
			eventManager.EventComplete();
		}
	}
}
