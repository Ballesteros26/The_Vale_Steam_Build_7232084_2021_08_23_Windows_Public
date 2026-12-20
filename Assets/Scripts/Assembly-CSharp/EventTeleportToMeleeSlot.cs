using UnityEngine;

public class EventTeleportToMeleeSlot : BaseEventLogic
{
	[SerializeField]
	private Transform _transform;

	[SerializeField]
	private CombatManager.eSlot _meleeSlot;

	protected override void EventStart()
	{
		if (_meleeSlot == CombatManager.eSlot.None)
		{
			Debug.LogError("Can't teleport to melee slot none");
		}
		else
		{
			Transform transform = CombatManager.MeleeSlot(_meleeSlot);
			_transform.position = transform.position;
			_transform.rotation = transform.rotation;
		}
		eventManager.EventComplete();
	}
}
