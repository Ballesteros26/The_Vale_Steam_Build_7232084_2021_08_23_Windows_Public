using UnityEngine;

public class EventTeleportPlayer : BaseEventLogic
{
	[SerializeField]
	private Transform _teleport;

	protected override void EventStart()
	{
		PlayerManager.Player.Teleport(_teleport.position, _teleport.rotation);
		eventManager.EventComplete();
	}
}
