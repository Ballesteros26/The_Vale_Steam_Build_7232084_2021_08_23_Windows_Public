using TMPro;
using UnityEngine;

public class MenuMagicButton : MenuItemAudioChain
{
	private enum MagicTypes
	{
		FavourBlock = 0,
		FavourHit = 1,
		FlamingSword = 2,
		FireShield = 3
	}

	[SerializeField]
	private string _entryDescription = string.Empty;

	[SerializeField]
	private MagicTypes _magicType;

	[SerializeField]
	private TMP_Text _text;

	private void OnEnable()
	{
		switch (_magicType)
		{
		case MagicTypes.FavourBlock:
			_text.text = string.Format(_entryDescription, PlayerManager.Player.BlockManaTier);
			break;
		case MagicTypes.FavourHit:
			_text.text = string.Format(_entryDescription, PlayerManager.Player.HitManaTier);
			break;
		case MagicTypes.FlamingSword:
			_text.text = string.Format(_entryDescription, PlayerManager.Player.FireSwordTier);
			break;
		case MagicTypes.FireShield:
			_text.text = string.Format(_entryDescription, PlayerManager.Player.FireWallTier);
			break;
		}
	}

	protected override SoundEvent[] GetAudioChain()
	{
		switch (_magicType)
		{
		case MagicTypes.FavourBlock:
			return PlayerManager.Player.RelicStats.BlockManaTierDescription(PlayerManager.Player.BlockManaTier);
		case MagicTypes.FavourHit:
			return PlayerManager.Player.RelicStats.HitManaTierDescription(PlayerManager.Player.HitManaTier);
		case MagicTypes.FlamingSword:
			return PlayerManager.Player.FireSwordStats.MagicTierDescription(PlayerManager.Player.FireSwordTier);
		case MagicTypes.FireShield:
			return PlayerManager.Player.FireWallStats.MagicTierDescription(PlayerManager.Player.FireWallTier);
		default:
			return null;
		}
	}
}
