public class EventPlayerStateChange : BaseEventLogic
{
	public bool enableSword = true;

	public bool enableShield = true;

	public bool enableBow;

	public bool enableFireSword = true;

	public bool enableFireWall = true;

	protected override void EventStart()
	{
		base.EventStart();
		PlayerManager.Player.enableBow = enableBow;
		PlayerManager.Player.enableShield = enableShield;
		PlayerManager.Player.enableSword = enableSword;
		PlayerManager.Player.enableFireSword = enableFireSword;
		PlayerManager.Player.enableFireWall = enableFireWall;
		eventManager.EventComplete();
	}
}
