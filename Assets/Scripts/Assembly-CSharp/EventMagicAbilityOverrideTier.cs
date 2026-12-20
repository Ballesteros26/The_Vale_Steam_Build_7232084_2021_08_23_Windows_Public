using UnityEngine;

public class EventMagicAbilityOverrideTier : BaseEventLogic
{
	private enum MagicAbilities
	{
		FireSword = 0,
		FireWall = 1
	}

	[SerializeField]
	private MagicAbilities _ability;

	[SerializeField]
	private int _tier;

	protected override void EventStart()
	{
		if (_ability == MagicAbilities.FireSword)
		{
			PlayerManager.Player.OverrideFireSwordTier = Mathf.Min(_tier, PlayerManager.Player.FireSwordStats.MaxTier);
		}
		else if (_ability == MagicAbilities.FireWall)
		{
			PlayerManager.Player.OverrideFireWallTier = Mathf.Min(_tier, PlayerManager.Player.FireWallStats.MaxTier);
		}
		eventManager.EventComplete();
	}
}
