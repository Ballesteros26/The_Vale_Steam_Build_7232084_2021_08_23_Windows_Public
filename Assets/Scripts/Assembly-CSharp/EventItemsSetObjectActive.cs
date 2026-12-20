using UnityEngine;

public class EventItemsSetObjectActive : BaseEventLogic
{
	[SerializeField]
	private ItemStats[] _items = new ItemStats[0];

	[SerializeField]
	private GameObject _activeObject;

	protected override void EventStart()
	{
		if (_items.Length != 0)
		{
			bool flag = false;
			for (int i = 0; i < _items.Length; i++)
			{
				if (_items[i] == PlayerManager.Player.WeaponStats)
				{
					flag = true;
					break;
				}
				if (_items[i] == PlayerManager.Player.WeaponRangedStats)
				{
					flag = true;
					break;
				}
				if (_items[i] == PlayerManager.Player.ArmourSet)
				{
					flag = true;
					break;
				}
				if (_items[i] == PlayerManager.Player.ShieldStats)
				{
					flag = true;
					break;
				}
			}
			if (flag && (bool)_activeObject)
			{
				_activeObject.SetActive(value: true);
			}
		}
		else
		{
			Debug.LogWarning("EventItemsSetObjectActive: You need to add items to event " + base.gameObject.name, base.gameObject);
		}
		eventManager.EventComplete();
	}
}
