using UnityEngine;

public class EventStoryFlagSetFlag : BaseEventLogic
{
	[SerializeField]
	private StoryFlag _storyFlag;

	[SerializeField]
	private bool _SetValue = true;

	[SerializeField]
	private bool _questComplete;

	protected override void EventStart()
	{
		if ((bool)_storyFlag)
		{
			_storyFlag.Value = _SetValue;
			if (_questComplete && _SetValue)
			{
				PlayerManager.Player.QuestComplete = _storyFlag;
			}
		}
		else
		{
			Debug.LogWarning("EventStoryFlagSetFlag: You need to assign a story flag ", base.gameObject);
		}
		eventManager.EventComplete();
	}
}
