using System;
using UnityEngine;

public class PlatformManager : Manager<PlatformManager>
{
	[SerializeField]
	[EnumArray(typeof(ePlatform))]
	private Platform[] _platforms = new Platform[0];

	private Platform _platform;

	private bool _controllerDisconnected;

	private string _currentRichPresence = string.Empty;

	private bool _saving;

	private bool _loading;

	private bool _saveDataExists;

	[SerializeField]
	private GameSaveData _saveData;

	private LoadGameTask _loadGameTask = new LoadGameTask();

	private SaveGameTask _saveGameTask = new SaveGameTask();

	[SerializeField]
	private MessageInfo _controllerDisconnect;

	public static ePlatform ActivePlatform { get; private set; }

	public static bool Saving => Manager<PlatformManager>.Instance._saving;

	public static bool Loading => Manager<PlatformManager>.Instance._loading;

	public static bool SaveDataExists => Manager<PlatformManager>.Instance._saveDataExists;

	public static MessageInfo ControllerDisconnect => Manager<PlatformManager>.Instance._controllerDisconnect;

	public static string SaveDataLevel { get; set; }

	public static bool ShouldDisplayUserInfo()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			return Manager<PlatformManager>.Instance._platform.ShouldDisplayUserInfo();
		}
		return false;
	}

	public static bool ShouldShowAutosaveSpash()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			return Manager<PlatformManager>.Instance._platform.ShouldShowAutosaveSpash();
		}
		return false;
	}

	public static string GetActiveUserName()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			return Manager<PlatformManager>.Instance._platform.GetActiveUserName();
		}
		return string.Empty;
	}

	public static void RequestSignIn()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			Manager<PlatformManager>.Instance._platform.RequestSignIn();
		}
	}

	public static void SetVibration(float intensity)
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			Manager<PlatformManager>.Instance._platform.SetVibration(intensity);
		}
	}

	public static void SetPresence(string text)
	{
		if (Application.isEditor)
		{
			Manager<PlatformManager>.Instance._currentRichPresence = text;
		}
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			Manager<PlatformManager>.Instance._platform.SetPresence(text);
		}
	}

	public static void Award(int awardID)
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			Manager<PlatformManager>.Instance._platform.Award(awardID);
		}
	}

	public static void CheckForEngagement()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			Manager<PlatformManager>.Instance._platform.CheckForEngagement();
		}
	}

	public static bool CheckForUserConnect()
	{
		if ((bool)Manager<PlatformManager>.Instance._platform)
		{
			return Manager<PlatformManager>.Instance._platform.CheckForUserConnect();
		}
		return false;
	}

	public static void LoadSaveGame(Action loadGameDone = null)
	{
		Manager<PlatformManager>.Instance._loading = true;
		Manager<PlatformManager>.Instance._saveDataExists = false;
		Manager<PlatformManager>.Instance._loadGameTask.loadGameDone = loadGameDone;
		Manager<PlatformManager>.Instance._platform.LoadGameAsync(Manager<PlatformManager>.Instance._loadGameTask);
	}

	public static void LoadGameDone(byte[] buffer, Action loadGameDone)
	{
		Manager<PlatformManager>.Instance._loading = false;
		if (buffer != null)
		{
			Manager<PlatformManager>.Instance._saveData.ReadFromBuffer(buffer);
			Manager<PlatformManager>.Instance._saveDataExists = true;
		}
		ConvertSaveToGame();
		loadGameDone?.Invoke();
	}

	public static void ConvertSaveToGame()
	{
		Manager<PlatformManager>.Instance._saveData.ConvertSaveToGame();
	}

	public static void SaveGame(string nextLevel = "")
	{
		Manager<PlatformManager>.Instance._saving = true;
		Hud.SaveGameStart();
		if (nextLevel != "")
		{
			SaveDataLevel = nextLevel;
			Manager<PlatformManager>.Instance._saveData.ConvertGameToSave(fullSave: true);
		}
		else
		{
			Manager<PlatformManager>.Instance._saveData.ConvertGameToSave(fullSave: false);
		}
		Manager<PlatformManager>.Instance._saveGameTask.buffer = Manager<PlatformManager>.Instance._saveData.WriteToBuffer();
		Manager<PlatformManager>.Instance._platform.SaveGameAsync(Manager<PlatformManager>.Instance._saveGameTask);
	}

	public static void SaveGameDone()
	{
		Manager<PlatformManager>.Instance._saving = false;
		Manager<PlatformManager>.Instance._saveDataExists = true;
		Hud.SaveGameFinish();
	}

	public static void ClearSaveGame(bool fullClear)
	{
		Manager<PlatformManager>.Instance._saveDataExists = false;
		Manager<PlatformManager>.Instance._saveData.ClearSaveData(fullClear);
	}

	private void Awake()
	{
		for (int i = 0; i < _platforms.Length; i++)
		{
			if (_platforms[i].isActiveAndEnabled)
			{
				Debug.LogWarning(string.Concat("Platform ", _platforms[i], " should be disabled by default"));
			}
			if (_platforms[i].ActivatePlatform())
			{
				ActivePlatform = (ePlatform)i;
				_platforms[i].gameObject.SetActive(value: true);
				_platform = _platforms[i];
			}
		}
		if (_platform == null)
		{
			Debug.LogWarning("No platform enabled!");
		}
	}

	private void Start()
	{
		SetPresence("PresenceIdle");
		_platform.PlatformStart();
	}

	private void Update()
	{
		_platform.PlatformUpdate();
		if (_platform.ShouldPollForControllerLoss())
		{
			PollForControllerLoss();
		}
	}

	private void OnDestroy()
	{
		_platform.PlatformDestroy();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (!Application.isEditor && !focus)
		{
			MenuPause.OpenMenu();
		}
	}

	private void PollForControllerLoss()
	{
		if (!Manager<PlatformManager>._isApplicationQuitting && GameManager.ActiveUser != -1 && !SceneController.LevelLoading)
		{
			if (!_controllerDisconnected && !_platform.IsControllerActive())
			{
				_controllerDisconnected = true;
				MenuPause.OpenMenu();
				Hud.QueueMessageBox(ControllerDisconnect);
			}
			else if (_controllerDisconnected && _platform.IsControllerActive())
			{
				_controllerDisconnected = false;
			}
		}
	}
}
