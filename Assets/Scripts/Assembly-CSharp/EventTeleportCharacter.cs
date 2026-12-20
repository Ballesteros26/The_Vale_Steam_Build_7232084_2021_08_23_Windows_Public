using UnityEngine;

public class EventTeleportCharacter : BaseEventLogic
{
	[SerializeField]
	private Character _character;

	[SerializeField]
	private Transform _teleport;

	protected override void EventStart()
	{
		if ((bool)_character)
		{
			_character.Teleport(_teleport.position, _teleport.rotation);
		}
		eventManager.EventComplete();
	}
}
