using UnityEngine;

public class EventRelicIncreaseTier : BaseEventLogic
{
	private enum RelicTiers
	{
		BlockMana = 0,
		HitMana = 1
	}

	[SerializeField]
	private RelicTiers _relicTier;

	protected override void EventStart()
	{
		if (_relicTier == RelicTiers.BlockMana)
		{
			PlayerManager.Player.BlockManaTier = Mathf.Min(PlayerManager.Player.BlockManaTier + 1, PlayerManager.Player.RelicStats.MaxBlockManaTier);
		}
		else if (_relicTier == RelicTiers.HitMana)
		{
			PlayerManager.Player.HitManaTier = Mathf.Min(PlayerManager.Player.HitManaTier + 1, PlayerManager.Player.RelicStats.MaxHitManaTier);
		}
		eventManager.EventComplete();
	}
}
