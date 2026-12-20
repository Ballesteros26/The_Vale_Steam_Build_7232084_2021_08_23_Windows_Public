using UnityEngine;

public class EventDifficultyBrancher : BaseEventLogic
{
	[SerializeField]
	private GameObject[] _easyEnableObjects = new GameObject[0];

	[SerializeField]
	private GameObject[] _normalEnableObjects = new GameObject[0];

	[SerializeField]
	private GameObject[] _hardEnableObjects = new GameObject[0];

	protected override void EventStart()
	{
		switch (CombatManager.Difficulty)
		{
		case CombatManager.Difficulties.Easy:
			EnableObjects(_easyEnableObjects);
			break;
		case CombatManager.Difficulties.Normal:
			EnableObjects(_normalEnableObjects);
			break;
		case CombatManager.Difficulties.Hard:
			EnableObjects(_hardEnableObjects);
			break;
		default:
			Debug.LogError("Need to support this difficulty");
			break;
		}
		eventManager.EventComplete();
	}

	private void EnableObjects(GameObject[] gameObjects)
	{
		foreach (GameObject gameObject in gameObjects)
		{
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: true);
			}
		}
	}
}
