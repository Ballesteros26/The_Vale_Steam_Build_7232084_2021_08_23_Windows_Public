using System;
using UnityEngine;

public class EventShop : BaseEventLogic
{
	[Serializable]
	public class Item
	{
		public ItemStats item;

		public DialogueLine[] primaryDialogues = new DialogueLine[0];

		public DialogueLine secondaryDialogue;

		[NonSerialized]
		public bool playedDialog;

		public DialogueLine purchased;

		public DialogueLine itemSound;
	}

	[SerializeField]
	private MenuShop _menuShop;

	[Header("Items")]
	[SerializeField]
	private Item[] _items = new Item[0];

	public Item[] Items => _items;

	public void LeaveShop()
	{
		eventManager.EventComplete();
	}

	protected override void EventStart()
	{
		base.EventStart();
		for (int i = 0; i < _items.Length; i++)
		{
			_items[i].playedDialog = false;
		}
		_menuShop.Initialize(this);
	}
}
