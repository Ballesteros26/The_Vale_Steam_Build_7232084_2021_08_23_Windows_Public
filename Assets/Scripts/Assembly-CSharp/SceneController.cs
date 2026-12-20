using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : Manager<SceneController>
{
	[SerializeField]
	private string[] _persistantSoundBanks = new string[0];

	private static string INIT_SCENE = "Init";

	[SerializeField]
	private float _minimumLoadTime;

	private float _startLoadTime;

	private bool _bankLoading;

	public static Action<LoadingEvent> OnLevelLoading { get; set; }

	public static Action OnLevelLoaded { get; set; }

	public static string CurrentLevel { get; private set; }

	public static bool LevelLoading { get; private set; }

	public static bool Initialized { get; private set; }

	private void Start()
	{
		for (int i = 0; i < _persistantSoundBanks.Length; i++)
		{
			if (Application.isEditor)
			{
				AkBankManager.LoadBank(_persistantSoundBanks[i], decodeBank: false, saveDecodedBank: false);
			}
			else
			{
				AkBankManager.LoadBankAsync(_persistantSoundBanks[i]);
			}
		}
		if (SceneManager.sceneCount == 1)
		{
			SplashScreens.DisplaySplashScreens();
			GameManager.LoadMainMenu();
		}
		else if (SceneManager.sceneCount == 2)
		{
			if (Application.isEditor)
			{
				CurrentLevel = SceneManager.GetSceneAt(1).name;
				AkBankManager.LoadBank(CurrentLevel, decodeBank: false, saveDecodedBank: false);
				if (CurrentLevel == INIT_SCENE)
				{
					Debug.LogError(INIT_SCENE + " Scene needs to be before " + SceneManager.GetSceneAt(0).name);
				}
				if (CurrentLevel != GameManager.MainMenuScene)
				{
					PlatformManager.LoadSaveGame();
					PlatformManager.SetPresence("PresenceInGame");
					GameManager.SetActiveUserInEditor();
				}
				OnLevelLoaded();
			}
			else
			{
				Debug.LogError("Too Many Scenes Loaded!");
			}
		}
		else
		{
			Debug.LogError("Too Many Scenes Loaded!");
		}
		if (PlatformManager.Loading)
		{
			StartCoroutine(WaitForLoad());
		}
		else
		{
			Initialized = true;
		}
	}

	private IEnumerator WaitForLoad()
	{
		while (PlatformManager.Loading)
		{
			yield return null;
		}
		Initialized = true;
	}

	public static void LoadScene(string sceneName)
	{
		if (LevelLoading)
		{
			Debug.LogError("Can't load scene " + sceneName + " because we are already loading");
		}
		else
		{
			Manager<SceneController>.Instance.StartCoroutine(Manager<SceneController>.Instance.LoadSceneAsync(sceneName));
		}
	}

	public static void Reload()
	{
		if (LevelLoading)
		{
			Debug.LogError("Can't reload as we are already loading");
		}
		else
		{
			Manager<SceneController>.Instance.StartCoroutine(Manager<SceneController>.Instance.LoadSceneAsync(CurrentLevel));
		}
	}

	private IEnumerator LoadSceneAsync(string sceneName)
	{
		LevelLoading = true;
		_startLoadTime = Time.realtimeSinceStartup;
		if (CurrentLevel == sceneName)
		{
			OnLevelLoading?.Invoke(LoadingEvent.Reload);
		}
		else
		{
			OnLevelLoading?.Invoke(LoadingEvent.NewLevel);
		}
		if (CurrentLevel != null)
		{
			AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(CurrentLevel);
			while (!asyncUnload.isDone)
			{
				yield return null;
			}
			AkBankManager.UnloadBank(CurrentLevel);
			yield return null;
		}
		AkBankManager.LoadBankAsync(sceneName, BackCallback);
		_bankLoading = true;
		while (_bankLoading)
		{
			yield return null;
		}
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		while (!asyncLoad.isDone)
		{
			yield return null;
		}
		while (Time.realtimeSinceStartup - _startLoadTime <= _minimumLoadTime)
		{
			yield return null;
		}
		CurrentLevel = sceneName;
		OnLevelLoaded?.Invoke();
		LevelLoading = false;
	}

	private void BackCallback(uint in_bankID, IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie)
	{
		_bankLoading = false;
	}
}
