using TMPro;
using UnityEngine;

public class MenuButtonEquipment : MenuItemAudioChain
{
	[SerializeField]
	private ItemStats.eItemType _itemType;

	[SerializeField]
	private TMP_Text _text;

	[SerializeField]
	private MenuEquipmentStats _enableMenu;

	[SerializeField]
	private GameObject _disableMenu;

	private void OnEnable()
	{
		_text.text = PlayerManager.Player.GetInventoryItemStats(_itemType).ItemDescription.Text[0];
	}

	protected override SoundEvent[] GetAudioChain()
	{
		return PlayerManager.Player.GetInventoryItemStats(_itemType).ItemDescription.Audio;
	}

	public override bool CanSubmit()
	{
		return true;
	}

	public override void Submit()
	{
		_enableMenu.OpenStatsMenu(_itemType);
		_disableMenu.SetActive(value: false);
	}
}
