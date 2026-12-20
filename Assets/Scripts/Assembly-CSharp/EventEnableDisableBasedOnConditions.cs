using System;
using UnityEngine;

public class EventEnableDisableBasedOnConditions : BaseEventLogic
{
	[Serializable]
	public class Condition
	{
		public StoryFlag Flag;

		public bool CompareValue;
	}

	[Header("Conditions")]
	[SerializeField]
	private Condition[] _conditions = new Condition[1];

	[SerializeField]
	private int _numberOfConditionsToPass = 1;

	[Header("Game Objects")]
	[SerializeField]
	private GameObject[] _enableGameObjects = new GameObject[0];

	[SerializeField]
	private GameObject[] _disableGameObjects = new GameObject[0];

	protected override void EventStart()
	{
		int num = 0;
		Condition[] conditions = _conditions;
		foreach (Condition condition in conditions)
		{
			if ((bool)condition.Flag && condition.Flag.Value == condition.CompareValue)
			{
				num++;
			}
		}
		if (num >= _numberOfConditionsToPass)
		{
			GameObject[] enableGameObjects = _enableGameObjects;
			foreach (GameObject gameObject in enableGameObjects)
			{
				if ((bool)gameObject)
				{
					gameObject.SetActive(value: true);
				}
			}
			enableGameObjects = _disableGameObjects;
			foreach (GameObject gameObject2 in enableGameObjects)
			{
				if ((bool)gameObject2)
				{
					gameObject2.SetActive(value: false);
				}
			}
		}
		eventManager.EventComplete();
	}
}
