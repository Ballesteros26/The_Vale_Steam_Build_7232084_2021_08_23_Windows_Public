using UnityEngine;

public class DummyCharacter : Character
{
	[Header("Sound Sources")]
	[SerializeField]
	private Transform _head;

	[SerializeField]
	private Transform _body;

	[SerializeField]
	private Transform _feet;

	[Header("Sound Containers")]
	[SerializeField]
	private MovementSet _movementSet;

	[SerializeField]
	private Armour _armourSet;

	[SerializeField]
	private VoiceSet _voiceSet;

	public override eFaction Faction => eFaction.Enemy;

	public override Transform Head => _head;

	public override Transform Body => _body;

	public override Transform Feet => _feet;

	public override Transform Impact => _body;

	public override MovementSet MovementSet => _movementSet;

	public override Armour ArmourSet => _armourSet;

	public override VoiceSet VoiceSet => _voiceSet;

	public int Damage { get; private set; }

	public void ResetDamage()
	{
		Damage = 0;
	}

	protected override void NotifyHit(Weapon weapon)
	{
		base.NotifyHit(weapon);
		ProcessHit(weapon);
	}

	protected override void NotifyDamaged(int damage, bool criticalHit, bool heavyAttack)
	{
		base.NotifyDamaged(damage, criticalHit, heavyAttack);
		Damage += damage;
		PlayerManager.IncreaseReactionCount(PlayerManager.eReactEvent.InjuredEnemy);
	}
}
