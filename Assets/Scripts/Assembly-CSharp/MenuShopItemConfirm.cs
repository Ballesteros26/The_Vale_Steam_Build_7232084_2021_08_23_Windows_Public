using System.Collections;
using TMPro;
using UnityEngine;

public class MenuShopItemConfirm : MonoBehaviour
{
	[SerializeField]
	private MenuShop _menuShop;

	[SerializeField]
	private string _considerPrompt = string.Empty;

	[SerializeField]
	private TMP_Text _considerText;

	private bool _canCancel;

	private bool _canConfirm;

	private EventShop.Item _shopItem;

	private int _salvageCost;

	private SoundEvent _currentSoundEvent;

	private void Update()
	{
		if (InputManager.PriorityActive(InputPriority.Game))
		{
			if (_canCancel && InputManager.MenuCancel.triggered)
			{
				StopAllCoroutines();
				SoundManager.StopSound(_currentSoundEvent, GetInstanceID());
				PlayerManager.CoinPlayback.Stop();
				_menuShop.Startup();
				base.gameObject.SetActive(value: false);
			}
			else if (_canConfirm && InputManager.MenuConfirm.triggered)
			{
				StopAllCoroutines();
				SoundManager.StopSound(_currentSoundEvent, GetInstanceID());
				PlayerManager.CoinPlayback.Stop();
				_canConfirm = false;
				_canCancel = false;
				StartCoroutine(PlayConfirmedPrompt());
			}
		}
	}

	public void SetItem(EventShop.Item shopItem)
	{
		base.gameObject.SetActive(value: true);
		_shopItem = shopItem;
		_canCancel = true;
		_canConfirm = true;
		int num = 0;
		ItemStats inventoryItemStats = PlayerManager.Player.GetInventoryItemStats(shopItem.item.ItemType);
		if ((bool)inventoryItemStats)
		{
			num = inventoryItemStats.Cost;
		}
		_salvageCost = Mathf.Max(0, shopItem.item.Cost - num);
		StartCoroutine(PlayConsiderPrompt(inventoryItemStats));
	}

	private IEnumerator PlayConsiderPrompt(bool hasCurrentItem)
	{
		Transform soundT = PlayerManager.Player.SoundSource(Player.eSoundSources.Head);
		_considerText.text = string.Format(_considerPrompt, _salvageCost);
		yield return StartCoroutine(PlayAudioRoutine(_menuShop.ItemConfirmBridges[0], soundT));
		PlayerManager.CoinPlayback.PlayCoin(_salvageCost);
		while (PlayerManager.CoinPlayback.Playing || !InputManager.PriorityActive(InputPriority.Game))
		{
			yield return null;
		}
		if (hasCurrentItem)
		{
			yield return StartCoroutine(PlayAudioRoutine(_menuShop.ItemConfirmBridges[1], soundT));
		}
		yield return StartCoroutine(PlayAudioRoutine(_menuShop.ItemConfirmBridges[2], soundT));
		PlayerManager.CoinPlayback.PlayPlayerCoin();
		while (PlayerManager.CoinPlayback.Playing || !InputManager.PriorityActive(InputPriority.Game))
		{
			yield return null;
		}
		yield return StartCoroutine(PlayAudioRoutine(_menuShop.ItemConfirmPrompt, soundT));
	}

	private IEnumerator PlayConfirmedPrompt()
	{
		Transform source = PlayerManager.Player.SoundSource(Player.eSoundSources.Head);
		if (_salvageCost <= PlayerManager.Player.Coin)
		{
			yield return StartCoroutine(PlayAudioRoutine(_menuShop.PurchaseSound, source));
			PlayerManager.Player.GiveItem(_shopItem.item);
			PlayerManager.Player.Coin -= _salvageCost;
			_menuShop.UpdatePlayerCoin();
			yield return StartCoroutine(PlayAudioRoutine(_shopItem.itemSound.soundEvent, _shopItem.itemSound.Source));
			yield return StartCoroutine(PlayAudioRoutine(_shopItem.purchased.soundEvent, _shopItem.purchased.Source));
			PlatformManager.SaveGame(SceneController.CurrentLevel);
		}
		else
		{
			yield return StartCoroutine(PlayAudioRoutine(_menuShop.NoMoneyPrompt, source));
		}
		_menuShop.Startup();
		base.gameObject.SetActive(value: false);
	}

	private IEnumerator PlayAudioRoutine(SoundEvent audio, Transform source)
	{
		_currentSoundEvent = audio;
		if ((bool)_currentSoundEvent)
		{
			SoundManager.PlaySound(_currentSoundEvent, GetInstanceID(), source);
			while (SoundManager.IsSoundPlaying(_currentSoundEvent, GetInstanceID()))
			{
				yield return null;
			}
		}
	}
}
