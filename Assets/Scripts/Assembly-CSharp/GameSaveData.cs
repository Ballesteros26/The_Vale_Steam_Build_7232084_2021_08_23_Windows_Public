using System;
using System.IO;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "GameSaveData.asset", menuName = "GameSaveData")]
public class GameSaveData : SaveData
{
	private string Level = "";

	private int Gender;

	private int Coin;

	private int EquipmentMelee;

	private int EquipmentRanged;

	private int EquipmentArmour;

	private int EquipmentShield;

	private int Difficulty;

	private int StoryFlagsLength;

	private bool[] StoryFlags = new bool[0];

	private int MagicFireSwordTier;

	private int MagicFireWallTier;

	private int RelicBlockManaTier;

	private int RelicHitManaTier;

	private bool UseRumble = true;

	private float MasterVolume = 1f;

	private int QuestCompleteIndex;

	[SerializeField]
	private float _version;

	[Header("Equipment")]
	[SerializeField]
	private WeaponMeleeStatsPlayer[] _meleeWeapons = new WeaponMeleeStatsPlayer[0];

	[SerializeField]
	private WeaponRangedStats[] _rangedWeapons = new WeaponRangedStats[0];

	[SerializeField]
	private Armour[] _armour = new Armour[0];

	[SerializeField]
	private ShieldStats[] _shields = new ShieldStats[0];

	[Header("Story Flags")]
	[SerializeField]
	private StoryFlag[] _storyFlags = new StoryFlag[0];

	public void ClearSaveData(bool fullClear)
	{
		Level = "";
		Gender = 0;
		Coin = 0;
		EquipmentMelee = 0;
		EquipmentRanged = 0;
		EquipmentArmour = 0;
		EquipmentShield = 0;
		Difficulty = 0;
		StoryFlagsLength = _storyFlags.Length;
		StoryFlags = new bool[StoryFlagsLength];
		for (int i = 0; i < StoryFlags.Length; i++)
		{
			StoryFlags[i] = false;
		}
		MagicFireSwordTier = 0;
		MagicFireWallTier = 0;
		RelicBlockManaTier = 0;
		RelicHitManaTier = 0;
		QuestCompleteIndex = 0;
		if (fullClear)
		{
			UseRumble = true;
			MasterVolume = 1f;
		}
		ConvertSaveToGame();
	}

	protected override void InternalWriteToBuffer(BinaryWriter writer)
	{
		writer.Write(Level);
		writer.Write(Gender);
		writer.Write(Coin);
		writer.Write(EquipmentMelee);
		writer.Write(EquipmentRanged);
		writer.Write(EquipmentArmour);
		writer.Write(EquipmentShield);
		writer.Write(Difficulty);
		writer.Write(MagicFireSwordTier);
		writer.Write(MagicFireWallTier);
		writer.Write(RelicBlockManaTier);
		writer.Write(RelicHitManaTier);
		writer.Write(UseRumble);
		writer.Write(MasterVolume);
		writer.Write(QuestCompleteIndex);
		writer.Write(StoryFlagsLength);
		for (int i = 0; i < StoryFlags.Length; i++)
		{
			writer.Write(StoryFlags[i]);
		}
	}

	protected override void InternalReadFromBuffer(BinaryReader reader)
	{
		if (SaveVersion != _version)
		{
			Debug.LogError("Save Game Mismatch. Yours: " + SaveVersion + " Game: " + _version + ". Create new save to avoid bugs");
		}
		Level = reader.ReadString();
		Gender = reader.ReadInt32();
		Coin = reader.ReadInt32();
		EquipmentMelee = reader.ReadInt32();
		EquipmentRanged = reader.ReadInt32();
		EquipmentArmour = reader.ReadInt32();
		EquipmentShield = reader.ReadInt32();
		Difficulty = reader.ReadInt32();
		MagicFireSwordTier = reader.ReadInt32();
		MagicFireWallTier = reader.ReadInt32();
		RelicBlockManaTier = reader.ReadInt32();
		RelicHitManaTier = reader.ReadInt32();
		UseRumble = reader.ReadBoolean();
		MasterVolume = reader.ReadSingle();
		QuestCompleteIndex = reader.ReadInt32();
		StoryFlagsLength = reader.ReadInt32();
		StoryFlags = new bool[StoryFlagsLength];
		for (int i = 0; i < StoryFlagsLength; i++)
		{
			StoryFlags[i] = reader.ReadBoolean();
		}
	}

	public override void ConvertSaveToGame()
	{
		PlatformManager.SaveDataLevel = Level;
		PlayerManager.Player.Gender = Player.eGender.Female;
		PlayerManager.Player.Coin = Coin;
		PlayerManager.Player.GiveItem(ItemStats.eItemType.MeleeWeapon, IndexToItem(ItemStats.eItemType.MeleeWeapon, EquipmentMelee));
		PlayerManager.Player.GiveItem(ItemStats.eItemType.RangedWeapon, IndexToItem(ItemStats.eItemType.RangedWeapon, EquipmentRanged));
		PlayerManager.Player.GiveItem(ItemStats.eItemType.Armour, IndexToItem(ItemStats.eItemType.Armour, EquipmentArmour));
		PlayerManager.Player.GiveItem(ItemStats.eItemType.Shield, IndexToItem(ItemStats.eItemType.Shield, EquipmentShield));
		CombatManager.Difficulty = (CombatManager.Difficulties)Difficulty;
		PlayerManager.Player.FireSwordTier = MagicFireSwordTier;
		PlayerManager.Player.FireWallTier = MagicFireWallTier;
		PlayerManager.Player.BlockManaTier = RelicBlockManaTier;
		PlayerManager.Player.HitManaTier = RelicHitManaTier;
		InputManager.UseRumble = UseRumble;
		SoundManager.MasterVolume = MasterVolume;
		for (int i = 0; i < StoryFlagsLength; i++)
		{
			if (i < _storyFlags.Length)
			{
				if ((bool)_storyFlags[i])
				{
					_storyFlags[i].Value = StoryFlags[i];
				}
			}
			else
			{
				Debug.LogWarning("We have more story flags in our save file then in the game data structure. Index: " + i);
			}
		}
		PlayerManager.Player.QuestComplete = _storyFlags[QuestCompleteIndex];
	}

	public override void ConvertGameToSave(bool fullSave)
	{
		SaveVersion = _version;
		if (fullSave)
		{
			Level = PlatformManager.SaveDataLevel;
			Gender = (int)PlayerManager.Player.Gender;
			Coin = PlayerManager.Player.Coin;
			EquipmentMelee = ItemToIndex(PlayerManager.Player.InventoryWeaponStats);
			EquipmentRanged = ItemToIndex(PlayerManager.Player.InventoryWeaponRangedStats);
			EquipmentArmour = ItemToIndex(PlayerManager.Player.InventoryArmourSet);
			EquipmentShield = ItemToIndex(PlayerManager.Player.InventoryShieldStats);
			StoryFlags = new bool[_storyFlags.Length];
			StoryFlagsLength = _storyFlags.Length;
			for (int i = 0; i < StoryFlags.Length; i++)
			{
				if ((bool)_storyFlags[i])
				{
					StoryFlags[i] = _storyFlags[i].Value;
				}
				else
				{
					StoryFlags[i] = false;
				}
			}
			MagicFireSwordTier = PlayerManager.Player.FireSwordTier;
			MagicFireWallTier = PlayerManager.Player.FireWallTier;
			RelicBlockManaTier = PlayerManager.Player.BlockManaTier;
			RelicHitManaTier = PlayerManager.Player.HitManaTier;
			for (int j = 0; j < _storyFlags.Length; j++)
			{
				if (_storyFlags[j] == PlayerManager.Player.QuestComplete)
				{
					QuestCompleteIndex = j;
					break;
				}
			}
		}
		Difficulty = (int)CombatManager.Difficulty;
		UseRumble = InputManager.UseRumble;
		MasterVolume = SoundManager.MasterVolume;
	}

	private ItemStats IndexToItem(ItemStats.eItemType itemType, int index)
	{
		ItemStats result = null;
		switch (itemType)
		{
		case ItemStats.eItemType.MeleeWeapon:
			if (index < _meleeWeapons.Length)
			{
				result = _meleeWeapons[index];
			}
			break;
		case ItemStats.eItemType.RangedWeapon:
			if (index < _rangedWeapons.Length)
			{
				result = _rangedWeapons[index];
			}
			break;
		case ItemStats.eItemType.Armour:
			if (index < _armour.Length)
			{
				result = _armour[index];
			}
			break;
		case ItemStats.eItemType.Shield:
			if (index < _shields.Length)
			{
				result = _shields[index];
			}
			break;
		}
		return result;
	}

	private int ItemToIndex(ItemStats item)
	{
		int num = -1;
		if ((bool)item)
		{
			if (item.ItemType == ItemStats.eItemType.MeleeWeapon)
			{
				for (int i = 0; i < _meleeWeapons.Length; i++)
				{
					if (_meleeWeapons[i] == item)
					{
						num = i;
						break;
					}
				}
			}
			else if (item.ItemType == ItemStats.eItemType.RangedWeapon)
			{
				for (int j = 0; j < _rangedWeapons.Length; j++)
				{
					if (_rangedWeapons[j] == item)
					{
						num = j;
						break;
					}
				}
			}
			else if (item.ItemType == ItemStats.eItemType.Armour)
			{
				for (int k = 0; k < _armour.Length; k++)
				{
					if (_armour[k] == item)
					{
						num = k;
						break;
					}
				}
			}
			else if (item.ItemType == ItemStats.eItemType.Shield)
			{
				for (int l = 0; l < _shields.Length; l++)
				{
					if (_shields[l] == item)
					{
						num = l;
						break;
					}
				}
			}
		}
		if (!item)
		{
			num = 0;
		}
		else if (num == -1)
		{
			Debug.LogError(string.Concat("Save Error: item ", item, " needs to be added for the GameSaveData for save game to work! Defaulting to the first item in the list"));
			num = 0;
		}
		return num;
	}
}
