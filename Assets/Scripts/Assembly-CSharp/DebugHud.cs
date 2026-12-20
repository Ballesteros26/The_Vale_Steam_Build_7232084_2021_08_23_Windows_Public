using TMPro;
using UnityEngine;

public class DebugHud : MonoBehaviour
{
	[SerializeField]
	private Canvas _canvas;

	[SerializeField]
	private TextMeshProUGUI _fieldLevel;

	[SerializeField]
	private TextMeshProUGUI _fieldDifficulty;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerState;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerHP;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerMana;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerCoin;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerWeapon;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerBow;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerArmour;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerShield;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerFireSwordTier;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerFireWallTier;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerBlockManaTier;

	[SerializeField]
	private TextMeshProUGUI _fieldPlayerHitManaTier;

	private void Update()
	{
		if (_canvas.gameObject.activeSelf)
		{
			_fieldLevel.SetText("Level: " + SceneController.CurrentLevel);
			_fieldDifficulty.SetText("Difficulty: " + CombatManager.Difficulty);
			_fieldPlayerState.SetText("State: " + PlayerManager.Player.CurrentState);
			_fieldPlayerHP.SetText("HP: " + PlayerManager.Player.HitPoints);
			_fieldPlayerMana.SetText("Mana: " + PlayerManager.Player.Mana);
			_fieldPlayerCoin.SetText("Coin: " + PlayerManager.Player.Coin);
			_fieldPlayerWeapon.SetText("Weapon: " + GetObjectName(PlayerManager.Player.WeaponStats));
			_fieldPlayerWeapon.color = (PlayerManager.Player.IsWeaponOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerArmour.SetText("Armour: " + GetObjectName(PlayerManager.Player.ArmourSet));
			_fieldPlayerArmour.color = (PlayerManager.Player.IsArmourOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerShield.SetText("Shield: " + GetObjectName(PlayerManager.Player.ShieldStats));
			_fieldPlayerShield.color = (PlayerManager.Player.IsShieldOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerBow.SetText("Bow: " + GetObjectName(PlayerManager.Player.WeaponRangedStats));
			_fieldPlayerBow.color = (PlayerManager.Player.IsRangedWeaponOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerFireSwordTier.SetText("FireSword Tier: " + PlayerManager.Player.FireSwordTier);
			_fieldPlayerFireSwordTier.color = (PlayerManager.Player.IsFireSwordOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerFireWallTier.SetText("FireWall Tier: " + PlayerManager.Player.FireWallTier);
			_fieldPlayerFireWallTier.color = (PlayerManager.Player.IsFireWallOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerBlockManaTier.SetText("BlockMana Tier: " + PlayerManager.Player.BlockManaTier);
			_fieldPlayerBlockManaTier.color = (PlayerManager.Player.IsBlockManaOverride ? new Color(1f, 0.65f, 0f) : Color.white);
			_fieldPlayerHitManaTier.SetText("HitMana Tier: " + PlayerManager.Player.HitManaTier);
			_fieldPlayerHitManaTier.color = (PlayerManager.Player.IsHitManaOverride ? new Color(1f, 0.65f, 0f) : Color.white);
		}
	}

	private string GetObjectName(ScriptableObject scriptableObject)
	{
		if ((bool)scriptableObject)
		{
			return scriptableObject.name;
		}
		return "None";
	}
}
