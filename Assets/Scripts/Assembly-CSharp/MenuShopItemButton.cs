using System.Collections;
using TMPro;
using UnityEngine;

public class MenuShopItemButton : MenuListItem
{
	[SerializeField]
	private TMP_Text _text;

	[SerializeField]
	private MenuShopStats _menuShopStats;

	[SerializeField]
	private GameObject _disableMenu;

	private EventShop.Item _shopItem;

	private SoundEvent _currentDialogue;

	public void SetItem(EventShop.Item shopItem)
	{
		_shopItem = shopItem;
		if (_shopItem.item.ItemDescription.Text.Length != 0)
		{
			_text.text = _shopItem.item.ItemDescription.Text[0];
		}
		base.gameObject.SetActive(value: true);
	}

	public void ClearItem()
	{
		base.gameObject.SetActive(value: false);
	}

	public override bool CanSubmit()
	{
		return true;
	}

	public override void Submit()
	{
		_menuShopStats.OpenStatsMenu(_shopItem);
		_disableMenu.SetActive(value: false);
	}

	public override void Selected()
	{
		StartCoroutine(PlayItemDialogue());
	}

	public override void Deselected()
	{
		StopAllCoroutines();
		SoundManager.StopSound(_currentDialogue, GetInstanceID());
		SoundManager.StopSound(base.SubmitAudio, GetInstanceID());
	}

	private IEnumerator PlayItemDialogue()
	{
		if (!_shopItem.playedDialog)
		{
			_currentDialogue = _shopItem.itemSound.soundEvent;
			_shopItem.itemSound.PlayLine(GetInstanceID());
			while (_shopItem.itemSound.IsLinePlaying(GetInstanceID()))
			{
				yield return null;
			}
			DialogueLine[] primaryDialogues = _shopItem.primaryDialogues;
			foreach (DialogueLine dialogue in primaryDialogues)
			{
				_currentDialogue = dialogue.soundEvent;
				dialogue.PlayLine(GetInstanceID());
				while (dialogue.IsLinePlaying(GetInstanceID()))
				{
					yield return null;
				}
			}
			_shopItem.playedDialog = true;
		}
		else
		{
			_currentDialogue = _shopItem.secondaryDialogue.soundEvent;
			_shopItem.secondaryDialogue.PlayLine(GetInstanceID());
			while (_shopItem.secondaryDialogue.IsLinePlaying(GetInstanceID()))
			{
				yield return null;
			}
		}
		if ((bool)base.SubmitAudio)
		{
			SoundManager.PlaySound(base.SubmitAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}
}
