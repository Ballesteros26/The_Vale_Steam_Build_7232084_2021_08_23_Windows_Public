using System.Collections;
using TMPro;
using UnityEngine;

public class MenuShopStatsItem : MenuListItem
{
	[SerializeField]
	private TMP_Text _text;

	private int _statIndex;

	private MenuShopStats _menuShopStats;

	private SoundEvent _currentAudio;

	public void InitItem(int statIndex, MenuShopStats menuShopStats)
	{
		_statIndex = statIndex;
		_menuShopStats = menuShopStats;
		if ((bool)_menuShopStats.CurrentItem)
		{
			_text.text = string.Format(_menuShopStats.CompareDescription, _menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Text[0], _menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Text[1], _menuShopStats.CurrentItem.ItemStatDescriptions[_statIndex].Text[1]);
		}
		else
		{
			_text.text = string.Format(_menuShopStats.NoCompareDescription, _menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Text[0], _menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Text[1]);
		}
	}

	public override void Selected()
	{
		StartCoroutine(PlayItemStat());
	}

	public override void Deselected()
	{
		StopAllCoroutines();
		SoundManager.StopSound(_currentAudio, GetInstanceID());
		SoundManager.StopSound(base.SubmitAudio, GetInstanceID());
	}

	private IEnumerator PlayItemStat()
	{
		Transform soundT = PlayerManager.Player.SoundSource(Player.eSoundSources.Head);
		yield return StartCoroutine(PlayAudioRoutine(_menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Audio[0], soundT));
		yield return StartCoroutine(PlayAudioRoutine(_menuShopStats.BridgeAudios[0], soundT));
		for (int i = 1; i < _menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Audio.Length; i++)
		{
			yield return StartCoroutine(PlayAudioRoutine(_menuShopStats.ShopItem.item.ItemStatDescriptions[_statIndex].Audio[i], soundT));
		}
		if ((bool)_menuShopStats.CurrentItem)
		{
			yield return StartCoroutine(PlayAudioRoutine(_menuShopStats.BridgeAudios[1], soundT));
			for (int i = 1; i < _menuShopStats.CurrentItem.ItemStatDescriptions[_statIndex].Audio.Length; i++)
			{
				yield return StartCoroutine(PlayAudioRoutine(_menuShopStats.CurrentItem.ItemStatDescriptions[_statIndex].Audio[i], soundT));
			}
		}
		if ((bool)base.SubmitAudio)
		{
			SoundManager.PlaySound(base.SubmitAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}

	private IEnumerator PlayAudioRoutine(SoundEvent audio, Transform source)
	{
		_currentAudio = audio;
		if ((bool)_currentAudio)
		{
			SoundManager.PlaySound(_currentAudio, GetInstanceID(), source);
			while (SoundManager.IsSoundPlaying(_currentAudio, GetInstanceID()))
			{
				yield return null;
			}
		}
	}
}
