using System;
using UnityEngine;

public class GameManager : Manager<GameManager>
{
	public enum GameStates
	{
		InGame = 0,
		InMainMenu = 1
	}

	public enum InputModes
	{
		Controller = 0,
		Keyboard = 1
	}

	[SerializeField]
	private string _mainMenuScene = "";

	[SerializeField]
	[EnumArray(typeof(Hubs))]
	private HubInfoData[] _hubDatas = new HubInfoData[0];

	public static int SequencerCount;

	public const int USER_NONE = -1;

	private int _activeUser = -1;

	public static LocationType LocationType { get; set; }

	public static string MainMenuScene => Manager<GameManager>.Instance._mainMenuScene;

	public static HubInfoData HubData => Manager<GameManager>.Instance._hubDatas[(int)Hub];

	public static Hubs Hub { get; set; }

	public static bool isHub { get; set; }

	public static bool allowCharacterMenu { get; set; }

	public static bool UsePremonition { get; private set; }

	public static int PremonitionStage { get; set; }

	public static bool DisableAbandonQuest { get; set; }

	public static bool SequencerPlaying => SequencerCount > 0;

	public static GameStates GameState { get; set; }

	public static InputModes InputMode { get; set; }

	public static int ActiveUser
	{
		get
		{
			return Manager<GameManager>.Instance._activeUser;
		}
		set
		{
			if (Manager<GameManager>.Instance._activeUser != value)
			{
				PlatformManager.ClearSaveGame(fullClear: true);
				MenuPause.CloseMenu();
				MenuCharacter.CloseMenu();
				MenuUserDisconnect.CloseMenu();
				Manager<GameManager>.Instance._activeUser = value;
				OnActiveUserChanged?.Invoke();
				if (GameState == GameStates.InGame)
				{
					LoadMainMenu();
				}
			}
		}
	}

	public static Action OnActiveUserChanged { get; set; }

	public static Action OnUserDisplayInfoChanged { get; set; }

	public static GameObject MenuSelection
	{
		get
		{
			return InputManager.EventSystem.currentSelectedGameObject;
		}
		set
		{
			InputManager.EventSystem.SetSelectedGameObject(value);
		}
	}

	public static void SetActiveUserInEditor()
	{
		Manager<GameManager>.Instance._activeUser = 1;
	}

	private void Awake()
	{
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	public static void LoadMainMenu()
	{
		SceneController.LoadScene(Manager<GameManager>.Instance._mainMenuScene);
	}

	public static void PlayDeathSequence()
	{
		UsePremonition = true;
		SceneController.Reload();
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		if (loadingEvent == LoadingEvent.NewLevel)
		{
			UsePremonition = false;
			PremonitionStage = 0;
		}
		SequencerCount = 0;
		DisableAbandonQuest = false;
	}
}
