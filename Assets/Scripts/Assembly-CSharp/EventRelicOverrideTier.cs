using UnityEngine;

public class EventRelicOverrideTier : BaseEventLogic
{
	private enum Relics
	{
		BlockMana = 0,
		HitMana = 1
	}

	[SerializeField]
	private Relics _relic;

	[SerializeField]
	private int _tier;

	protected override void EventStart()
	{
		if (_relic == Relics.BlockMana)
		{
			PlayerManager.Player.OverrideBlockManaTier = Mathf.Min(_tier, PlayerManager.Player.RelicStats.MaxBlockManaTier);
		}
		else if (_relic == Relics.HitMana)
		{
			PlayerManager.Player.OverrideHitManaTier = Mathf.Min(_tier, PlayerManager.Player.RelicStats.MaxHitManaTier);
		}
		eventManager.EventComplete();
	}
}
