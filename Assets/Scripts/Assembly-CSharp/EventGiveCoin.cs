using UnityEngine;

public class EventGiveCoin : BaseEventLogic
{
	[SerializeField]
	private int _coin;

	protected override void EventStart()
	{
		PlayerManager.Player.Coin = Mathf.Max(PlayerManager.Player.Coin + _coin, 0);
		eventManager.EventComplete();
	}
}
