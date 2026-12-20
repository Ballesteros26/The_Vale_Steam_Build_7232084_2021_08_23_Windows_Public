using System.Collections;
using TMPro;
using UnityEngine;

public class MenuShop : MonoBehaviour
{
	[SerializeField]
	private GameObject _menuRoot;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private GameObject _leaveShopNotify;

	[Header("Coin")]
	[SerializeField]
	private string _coinDescription = string.Empty;

	[SerializeField]
	private TMP_Text _coinText;

	[Header("Items Menu")]
	[SerializeField]
	private GameObject _menuItems;

	[SerializeField]
	private MenuShopItemButton[] _menuItemButtons;

	[SerializeField]
	private SoundEvent _noMoreItemsPrompt;

	[Header("Item Confirm")]
	[SerializeField]
	private SoundEvent[] _itemConfirmBridges;

	[SerializeField]
	private SoundEvent _itemConfirmPrompt;

	[SerializeField]
	private SoundEvent _noMoneyPrompt;

	[SerializeField]
	private SoundEvent _purchaseSound;

	private EventShop _eventShop;

	public SoundEvent[] ItemConfirmBridges => _itemConfirmBridges;

	public SoundEvent ItemConfirmPrompt => _itemConfirmPrompt;

	public SoundEvent NoMoneyPrompt => _noMoneyPrompt;

	public SoundEvent PurchaseSound => _purchaseSound;

	public void Initialize(EventShop eventShop)
	{
		_eventShop = eventShop;
		Transform transform = CameraManager.HeadMove.transform;
		_menuRoot.transform.SetPositionAndRotation(transform.position, transform.rotation);
		Startup();
	}

	public void Startup()
	{
		bool flag = true;
		EventShop.Item[] items = _eventShop.Items;
		foreach (EventShop.Item item in items)
		{
			if (!PlayerManager.Player.HasItem(item.item))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			StartCoroutine(PlayNoMoreItems());
			return;
		}
		for (int j = 0; j < _menuItemButtons.Length; j++)
		{
			if (j < _eventShop.Items.Length && !PlayerManager.Player.HasItem(_eventShop.Items[j].item))
			{
				_menuItemButtons[j].SetItem(_eventShop.Items[j]);
			}
			else
			{
				_menuItemButtons[j].ClearItem();
			}
		}
		UpdatePlayerCoin();
		_menuItems.SetActive(value: true);
	}

	public void UpdatePlayerCoin()
	{
		_coinText.gameObject.SetActive(value: true);
		_coinText.text = string.Format(_coinDescription, PlayerManager.Player.Coin);
	}

	private IEnumerator PlayNoMoreItems()
	{
		SoundManager.PlaySound(_noMoreItemsPrompt, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Head));
		while (SoundManager.IsSoundPlaying(_noMoreItemsPrompt, GetInstanceID()))
		{
			yield return null;
		}
		ExitShop();
	}

	private void ExitShop()
	{
		_coinText.gameObject.SetActive(value: false);
		_leaveShopNotify.SetActive(value: false);
		_eventShop.LeaveShop();
		_eventShop = null;
	}

	private void Update()
	{
		if (!_eventShop)
		{
			return;
		}
		if (_canvasGroup.interactable)
		{
			if (MenuCharacter.Opened || MenuPause.Paused)
			{
				_canvasGroup.interactable = false;
				_canvasGroup.alpha = 0f;
				GameManager.MenuSelection = null;
			}
		}
		else if (!MenuCharacter.Opened && !MenuPause.Paused)
		{
			_canvasGroup.interactable = true;
			_canvasGroup.alpha = 1f;
		}
		if (_leaveShopNotify.activeSelf)
		{
			ExitShop();
		}
	}
}
