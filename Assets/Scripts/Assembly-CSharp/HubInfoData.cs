using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "HubData.asset", menuName = "Hub Data")]
public class HubInfoData : ScriptableObject
{
	[Serializable]
	public class DialogLine
	{
		public SoundEvent soundEvent;

		public Player.eSoundSources soundSource;
	}

	[Serializable]
	public class ConditionalExchange
	{
		public StoryFlag Flag;

		public DialogLine[] Exchange = new DialogLine[0];
	}

	[Header("Intro Exchange")]
	[SerializeField]
	private ConditionalExchange[] _travelIntroExchanges = new ConditionalExchange[0];

	[Header("Travel Gate")]
	[SerializeField]
	private StoryFlag _travelGateFlag;

	[Header("Success Exchange")]
	[SerializeField]
	private DialogLine[] _travelSuccess = new DialogLine[0];

	[Header("Fail Exchange")]
	[SerializeField]
	private ConditionalExchange[] _travelFailExchanges = new ConditionalExchange[0];

	[Header("Scenes")]
	[SerializeField]
	private string _hubSceneName = string.Empty;

	[SerializeField]
	private string _travelSceneName = string.Empty;

	public ConditionalExchange[] TravelIntroExchanges => _travelIntroExchanges;

	public StoryFlag TravelGateFlag => _travelGateFlag;

	public DialogLine[] TravelSuccess => _travelSuccess;

	public ConditionalExchange[] TravelFailExchanges => _travelFailExchanges;

	public string HubSceneName => _hubSceneName;

	public string TravelSceneName => _travelSceneName;
}
