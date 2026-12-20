using UnityEngine;

public class MenuShopStats : MenuSubMenu
{
	[Header("Menus")]
	[SerializeField]
	private MenuShopStatsItem[] _statItems;

	[SerializeField]
	private MenuShopItemConfirm _menuShopItemConfirm;

	[Header("Descriptions")]
	[SerializeField]
	private string _compareDescription = string.Empty;

	[SerializeField]
	private string _noCompareDescription = string.Empty;

	[Header("Bridge Audio")]
	[SerializeField]
	private SoundEvent[] _bridgeAudios = new SoundEvent[2];

	public MenuShopItemConfirm MenuShopItemConfirm => _menuShopItemConfirm;

	public string CompareDescription => _compareDescription;

	public string NoCompareDescription => _noCompareDescription;

	public SoundEvent[] BridgeAudios => _bridgeAudios;

	public EventShop.Item ShopItem { get; private set; }

	public ItemStats CurrentItem { get; private set; }

	public void OpenStatsMenu(EventShop.Item shopItem)
	{
		base.gameObject.SetActive(value: true);
		ShopItem = shopItem;
		CurrentItem = PlayerManager.Player.GetInventoryItemStats(shopItem.item.ItemType);
		for (int i = 0; i < _statItems.Length; i++)
		{
			if (i < ShopItem.item.ItemStatDescriptions.Length)
			{
				_statItems[i].gameObject.SetActive(value: true);
				_statItems[i].InitItem(i, this);
			}
			else
			{
				_statItems[i].gameObject.SetActive(value: false);
			}
		}
	}

	public override void Confirm()
	{
		MenuShopItemConfirm.SetItem(ShopItem);
		base.gameObject.SetActive(value: false);
	}
}
