public class WeaponMeleePlayer : WeaponMelee
{
	public override eFaction Faction => eFaction.Player;

	public override void ResetWeapon()
	{
		base.ResetWeapon();
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.PlayerSwings);
	}
}
