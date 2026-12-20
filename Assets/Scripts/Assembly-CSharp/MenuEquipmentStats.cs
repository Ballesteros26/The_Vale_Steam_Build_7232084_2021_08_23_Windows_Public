using UnityEngine;

public class MenuEquipmentStats : MonoBehaviour
{
	[SerializeField]
	private MenuItemEquipmentStats[] _statItems;

	[SerializeField]
	private string _statDescription = string.Empty;

	public void OpenStatsMenu(ItemStats.eItemType itemType)
	{
		base.gameObject.SetActive(value: true);
		int num = PlayerManager.Player.GetInventoryItemStats(itemType).ItemStatDescriptions.Length;
		ItemStats inventoryItemStats = PlayerManager.Player.GetInventoryItemStats(itemType);
		for (int i = 0; i < _statItems.Length; i++)
		{
			if (i < num)
			{
				string description = string.Format(_statDescription, inventoryItemStats.ItemStatDescriptions[i].Text[0], inventoryItemStats.ItemStatDescriptions[i].Text[1]);
				_statItems[i].gameObject.SetActive(value: true);
				_statItems[i].InitItem(i, itemType, description);
			}
			else
			{
				_statItems[i].gameObject.SetActive(value: false);
			}
		}
	}
}
