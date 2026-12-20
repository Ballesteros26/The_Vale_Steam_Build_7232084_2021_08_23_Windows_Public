using UnityEngine;

public class MenuCharacter : Manager<MenuCharacter>
{
	[Header("Menus")]
	[SerializeField]
	private GameObject _menuRoot;

	[SerializeField]
	private GameObject _menuTop;

	[SerializeField]
	private GameObject _menuTravelMap;

	[SerializeField]
	private GameObject _menuAbandonQuest;

	[SerializeField]
	private GameObject _menuMagic;

	[SerializeField]
	private GameObject[] _subMenus = new GameObject[0];

	[Header("Equipment Menu Items")]
	[SerializeField]
	private GameObject _menuItemWeapon;

	[SerializeField]
	private GameObject _menuItemArmour;

	[SerializeField]
	private GameObject _menuItemShield;

	[SerializeField]
	private GameObject _menuItemBow;

	[Header("Magic Menu Items")]
	[SerializeField]
	private GameObject _menuItemFavourBlock;

	[SerializeField]
	private GameObject _menuItemFavourHit;

	[SerializeField]
	private GameObject _menuItemFlamingSword;

	[SerializeField]
	private GameObject _menuItemFireShield;

	public static bool Opened { get; private set; }

	private void Update()
	{
		if ((!InputManager.PriorityActive(InputPriority.Game) && !InputManager.PriorityActive(InputPriority.UI)) || MenuPause.Paused)
		{
			return;
		}
		if (InputManager.MenuCharacter.triggered)
		{
			if (Opened)
			{
				CloseMenu();
			}
			else
			{
				OpenMenu();
			}
		}
		else if (InputManager.MenuCancel.triggered && Opened && _menuTop.activeSelf)
		{
			CloseMenu();
		}
	}

	public static void OpenMenu()
	{
		if (!Opened && GameManager.GameState == GameManager.GameStates.InGame && !SceneController.LevelLoading && GameManager.allowCharacterMenu)
		{
			Opened = true;
			Manager<MenuCharacter>.Instance._menuTop.SetActive(value: true);
			Manager<MenuCharacter>.Instance._menuTravelMap.SetActive(GameManager.Hub != Hubs.None && GameManager.isHub);
			Manager<MenuCharacter>.Instance._menuAbandonQuest.SetActive(GameManager.Hub != Hubs.None && !GameManager.isHub && !GameManager.DisableAbandonQuest);
			Manager<MenuCharacter>.Instance._menuItemWeapon.SetActive(PlayerManager.Player.WeaponStats != null);
			Manager<MenuCharacter>.Instance._menuItemArmour.SetActive(PlayerManager.Player.ArmourSet != null);
			Manager<MenuCharacter>.Instance._menuItemShield.SetActive(PlayerManager.Player.ShieldStats != null);
			Manager<MenuCharacter>.Instance._menuItemBow.SetActive(PlayerManager.Player.WeaponRangedStats != null);
			bool active = PlayerManager.Player.IsHitMana || PlayerManager.Player.IsBlockMana || PlayerManager.Player.IsFireSword || PlayerManager.Player.IsFireWall;
			Manager<MenuCharacter>.Instance._menuMagic.SetActive(active);
			Manager<MenuCharacter>.Instance._menuItemFavourBlock.SetActive(PlayerManager.Player.IsBlockMana);
			Manager<MenuCharacter>.Instance._menuItemFavourHit.SetActive(PlayerManager.Player.IsHitMana);
			Manager<MenuCharacter>.Instance._menuItemFlamingSword.SetActive(PlayerManager.Player.IsFireSword);
			Manager<MenuCharacter>.Instance._menuItemFireShield.SetActive(PlayerManager.Player.IsFireWall);
			GameObject[] subMenus = Manager<MenuCharacter>.Instance._subMenus;
			for (int i = 0; i < subMenus.Length; i++)
			{
				subMenus[i].SetActive(value: false);
			}
			Transform transform = CameraManager.HeadMove.transform;
			Manager<MenuCharacter>.Instance._menuRoot.transform.SetPositionAndRotation(transform.position, transform.rotation);
			SoundManager.PauseAllSounds(pause: true);
			InputManager.StopRumble();
			InputManager.SetInputPriority(InputPriority.UI);
			Manager<MenuCharacter>.Instance._menuRoot.SetActive(value: true);
			Time.timeScale = 0f;
		}
	}

	public static void CloseMenu()
	{
		if (Opened)
		{
			Opened = false;
			SoundManager.PauseAllSounds(pause: false);
			InputManager.UnsetInputPriority(InputPriority.UI);
			Manager<MenuCharacter>.Instance._menuRoot.SetActive(value: false);
			Time.timeScale = 1f;
		}
	}
}
