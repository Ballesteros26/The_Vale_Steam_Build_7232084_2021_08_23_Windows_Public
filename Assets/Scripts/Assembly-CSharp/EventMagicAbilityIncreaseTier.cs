using UnityEngine;

public class EventMagicAbilityIncreaseTier : BaseEventLogic
{
	private enum MagicAbilities
	{
		FireSword = 0,
		FireWall = 1
	}

	[SerializeField]
	private MagicAbilities _ability;

	protected override void EventStart()
	{
		if (_ability == MagicAbilities.FireSword)
		{
			PlayerManager.Player.FireSwordTier = Mathf.Min(PlayerManager.Player.FireSwordTier + 1, PlayerManager.Player.FireSwordStats.MaxTier);
		}
		else if (_ability == MagicAbilities.FireWall)
		{
			PlayerManager.Player.FireWallTier = Mathf.Min(PlayerManager.Player.FireWallTier + 1, PlayerManager.Player.FireWallStats.MaxTier);
		}
		eventManager.EventComplete();
	}
}
