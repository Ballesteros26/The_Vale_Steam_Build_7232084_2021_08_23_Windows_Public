using UnityEngine;

public class EventStoryFlagSetObjectActive : BaseEventLogic
{
	[SerializeField]
	private StoryFlag _storyFlag;

	[Header("Active Objects")]
	[SerializeField]
	private GameObject _trueObject;

	[SerializeField]
	private GameObject _falseObject;

	protected override void EventStart()
	{
		if ((bool)_storyFlag)
		{
			if (_storyFlag.Value)
			{
				if ((bool)_trueObject)
				{
					_trueObject.SetActive(value: true);
				}
			}
			else if ((bool)_falseObject)
			{
				_falseObject.SetActive(value: true);
			}
		}
		else
		{
			Debug.LogWarning("EventStoryFlagSetObjectActive: You need to assign a story flag", base.gameObject);
		}
		eventManager.EventComplete();
	}
}
