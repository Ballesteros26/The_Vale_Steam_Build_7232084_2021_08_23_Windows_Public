using System.Collections;
using UnityEngine;

public class MenuTravelMap : MonoBehaviour
{
	[SerializeField]
	private GameObject _menuTop;

	[Header("Sounds")]
	[SerializeField]
	private SoundEvent _soundMapOpen;

	[SerializeField]
	private SoundEvent _soundMapClose;

	[SerializeField]
	private SoundEvent _soundTravelConfirm;

	private void OnEnable()
	{
		StartCoroutine(TravelSequence());
	}

	private IEnumerator TravelSequence()
	{
		SoundManager.PlaySound(_soundMapOpen, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Body));
		while (SoundManager.IsSoundPlaying(_soundMapOpen, GetInstanceID()))
		{
			yield return null;
		}
		HubInfoData.ConditionalExchange[] travelIntroExchanges = GameManager.HubData.TravelIntroExchanges;
		foreach (HubInfoData.ConditionalExchange conditionalExchange in travelIntroExchanges)
		{
			if ((bool)conditionalExchange.Flag && !conditionalExchange.Flag.Value)
			{
				continue;
			}
			HubInfoData.DialogLine[] exchange = conditionalExchange.Exchange;
			foreach (HubInfoData.DialogLine line in exchange)
			{
				SoundManager.PlaySound(line.soundEvent, GetInstanceID(), PlayerManager.Player.SoundSource(line.soundSource));
				while (SoundManager.IsSoundPlaying(line.soundEvent, GetInstanceID()))
				{
					yield return null;
				}
			}
			break;
		}
		bool shouldTravel = false;
		bool shouldNotTravel = false;
		if (GameManager.HubData.TravelGateFlag.Value)
		{
			SoundManager.PlaySound(_soundTravelConfirm, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Body));
			while (!shouldTravel && !shouldNotTravel)
			{
				if (InputManager.MenuConfirm.triggered)
				{
					shouldTravel = true;
				}
				else if (InputManager.MenuCancel.triggered)
				{
					shouldNotTravel = true;
				}
				yield return null;
			}
			if (SoundManager.IsSoundPlaying(_soundTravelConfirm, GetInstanceID()))
			{
				SoundManager.StopSound(_soundTravelConfirm, GetInstanceID());
			}
		}
		else
		{
			travelIntroExchanges = GameManager.HubData.TravelFailExchanges;
			foreach (HubInfoData.ConditionalExchange conditionalExchange2 in travelIntroExchanges)
			{
				if ((bool)conditionalExchange2.Flag && !conditionalExchange2.Flag.Value)
				{
					continue;
				}
				HubInfoData.DialogLine[] exchange = conditionalExchange2.Exchange;
				foreach (HubInfoData.DialogLine line in exchange)
				{
					SoundManager.PlaySound(line.soundEvent, GetInstanceID(), PlayerManager.Player.SoundSource(line.soundSource));
					while (SoundManager.IsSoundPlaying(line.soundEvent, GetInstanceID()))
					{
						yield return null;
					}
				}
				break;
			}
		}
		if (shouldTravel)
		{
			HubInfoData.DialogLine[] exchange = GameManager.HubData.TravelSuccess;
			foreach (HubInfoData.DialogLine line in exchange)
			{
				SoundManager.PlaySound(line.soundEvent, GetInstanceID(), PlayerManager.Player.SoundSource(line.soundSource));
				while (SoundManager.IsSoundPlaying(line.soundEvent, GetInstanceID()))
				{
					yield return null;
				}
			}
			PlatformManager.SaveGame(GameManager.HubData.TravelSceneName);
			while (PlatformManager.Saving)
			{
				yield return null;
			}
			SceneController.LoadScene(GameManager.HubData.TravelSceneName);
			MenuCharacter.CloseMenu();
		}
		else
		{
			SoundManager.PlaySound(_soundMapClose, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.Body));
			while (SoundManager.IsSoundPlaying(_soundMapClose, GetInstanceID()))
			{
				yield return null;
			}
			base.gameObject.SetActive(value: false);
			_menuTop.SetActive(value: true);
		}
	}
}
