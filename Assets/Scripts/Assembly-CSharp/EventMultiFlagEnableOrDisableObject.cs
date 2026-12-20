using UnityEngine;

public class EventMultiFlagEnableOrDisableObject : BaseEventLogic
{
	private bool hasPlayed;

	[Tooltip("Story Flag track if event has played before and prevent repeating")]
	[SerializeField]
	private StoryFlag _hasPlayedFlag;

	[Tooltip("Story Flag track if event has played before and prevent repeating")]
	[SerializeField]
	private bool _isRepeatable;

	[Tooltip("List of flags and their matching bool values")]
	[SerializeField]
	private Conditions[] _conditions = new Conditions[0];

	[Tooltip("Object that will either be enabled or disabled")]
	[SerializeField]
	private GameObject _objectToEnableOrDisable;

	[Tooltip("True to enable, false to disable")]
	[SerializeField]
	private bool _enableObject;

	[Tooltip("True to keep this object enabled, false to disable this object")]
	[SerializeField]
	private bool _keepThisObjectEnabled;

	[Tooltip("Number of conditions that need to pass to count as a PASS if 0 then all must match")]
	[SerializeField]
	public int numberOfConditionsToPass;

	protected override void EventStart()
	{
		if (!_isRepeatable)
		{
			if (!_hasPlayedFlag)
			{
				Debug.LogError("EventMultiFlagEnableOrDisableObject missing Has Played Flag");
			}
			hasPlayed = _hasPlayedFlag.Value;
		}
		else
		{
			hasPlayed = false;
		}
		if (!hasPlayed)
		{
			int num = 0;
			for (int i = 0; i < _conditions.Length; i++)
			{
				if (_conditions[i].flagToCompare.Value != _conditions[i].flagCompareValue)
				{
					if (numberOfConditionsToPass == 0 || num + (_conditions.Length - i) < numberOfConditionsToPass)
					{
						break;
					}
				}
				else
				{
					num++;
				}
			}
			if ((num == _conditions.Length || (numberOfConditionsToPass != 0 && num >= numberOfConditionsToPass)) && (bool)_objectToEnableOrDisable)
			{
				_objectToEnableOrDisable.SetActive(_enableObject);
				if (!_isRepeatable)
				{
					_hasPlayedFlag.Value = true;
				}
				base.gameObject.SetActive(_keepThisObjectEnabled);
			}
		}
		eventManager.EventComplete();
	}
}
