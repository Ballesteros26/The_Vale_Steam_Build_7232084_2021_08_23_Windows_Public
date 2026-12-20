using TMPro;
using UnityEngine;

public class MenuItemEquipmentStats : MenuItemAudioChain
{
	[SerializeField]
	private TMP_Text _text;

	private ItemStats.eItemType _itemType;

	private int _statIndex;

	public void InitItem(int statIndex, ItemStats.eItemType itemType, string description)
	{
		_statIndex = statIndex;
		_itemType = itemType;
		_text.text = description;
	}

	protected override SoundEvent[] GetAudioChain()
	{
		return PlayerManager.Player.GetInventoryItemStats(_itemType).ItemStatDescriptions[_statIndex].Audio;
	}
}
