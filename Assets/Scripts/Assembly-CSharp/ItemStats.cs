using System;
using UnityEngine;

[Serializable]
public abstract class ItemStats : ScriptableObject
{
	public enum eItemType
	{
		MeleeWeapon = 0,
		RangedWeapon = 1,
		Armour = 2,
		Shield = 3
	}

	[Serializable]
	public class Description
	{
		public string[] Text = new string[2];

		public SoundEvent[] Audio = new SoundEvent[2];
	}

	[SerializeField]
	private Description _itemDescription;

	[SerializeField]
	private Description[] _itemStatDescriptions;

	[SerializeField]
	private int _cost;

	public abstract eItemType ItemType { get; }

	public Description ItemDescription => _itemDescription;

	public Description[] ItemStatDescriptions => _itemStatDescriptions;

	public int Cost => _cost;
}
