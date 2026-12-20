using System;
using Steamworks;
using UnityEngine;

public class PlatformPC_Steam : PlatformPC
{
	private CGameID _gameID;

	private CallResult<RemoteStorageFileWriteAsyncComplete_t> _onRemoteStorageFileWriteAsyncCompleteCallResult;

	private CallResult<RemoteStorageFileReadAsyncComplete_t> _onRemoteStorageFileReadAsyncCompleteCallResult;

	private Callback<UserStatsReceived_t> _userStatsReceived;

	private Callback<UserStatsStored_t> _userStatsStored;

	private Callback<UserAchievementStored_t> _userAchievementStored;

	public static bool Initialized { get; private set; }

	private SaveGameTask _saveGameTask { get; set; }

	private LoadGameTask _loadGameTask { get; set; }

	private string GameSaveDataFile => "TheVale.sav";

	public override bool ActivatePlatform()
	{
		return true;
	}

	public override void PlatformStart()
	{
		base.PlatformStart();
		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary((AppId_t)989790u))
			{
				Application.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + ex, this);
			Application.Quit();
			return;
		}
		Initialized = SteamAPI.Init();
		if (!Initialized)
		{
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return;
		}
		_gameID = new CGameID(SteamUtils.GetAppID());
		_onRemoteStorageFileWriteAsyncCompleteCallResult = CallResult<RemoteStorageFileWriteAsyncComplete_t>.Create(OnRemoteStorageFileWriteAsyncComplete);
		_onRemoteStorageFileReadAsyncCompleteCallResult = CallResult<RemoteStorageFileReadAsyncComplete_t>.Create(OnRemoteStorageFileReadAsyncComplete);
		_userStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
		_userStatsStored = Callback<UserStatsStored_t>.Create(OnUserStatsStored);
		_userAchievementStored = Callback<UserAchievementStored_t>.Create(OnAchievementStored);
		SteamUserStats.RequestCurrentStats();
	}

	public override void PlatformDestroy()
	{
		base.PlatformDestroy();
		if (Initialized)
		{
			SteamAPI.Shutdown();
		}
	}

	public override void PlatformUpdate()
	{
		base.PlatformUpdate();
		if (Initialized)
		{
			SteamAPI.RunCallbacks();
		}
	}

	public override void LoadGameAsync(LoadGameTask loadGameTask)
	{
		_loadGameTask = loadGameTask;
		if (SteamRemoteStorage.FileExists(GameSaveDataFile))
		{
			int fileSize = SteamRemoteStorage.GetFileSize(GameSaveDataFile);
			SteamAPICall_t hAPICall = SteamRemoteStorage.FileReadAsync(GameSaveDataFile, 0u, (uint)fileSize);
			_onRemoteStorageFileReadAsyncCompleteCallResult.Set(hAPICall);
		}
		else
		{
			loadGameTask.LoadComplete(null);
		}
	}

	private void OnRemoteStorageFileReadAsyncComplete(RemoteStorageFileReadAsyncComplete_t pCallback, bool bIOFailure)
	{
		byte[] array = null;
		if (pCallback.m_eResult == EResult.k_EResultOK)
		{
			array = new byte[pCallback.m_cubRead];
			SteamRemoteStorage.FileReadAsyncComplete(pCallback.m_hFileReadAsync, array, pCallback.m_cubRead);
		}
		_loadGameTask.LoadComplete(array);
	}

	public override void SaveGameAsync(SaveGameTask saveGameTask)
	{
		_saveGameTask = saveGameTask;
		SteamAPICall_t hAPICall = SteamRemoteStorage.FileWriteAsync(GameSaveDataFile, saveGameTask.buffer, (uint)saveGameTask.buffer.Length);
		_onRemoteStorageFileWriteAsyncCompleteCallResult.Set(hAPICall);
	}

	private void OnRemoteStorageFileWriteAsyncComplete(RemoteStorageFileWriteAsyncComplete_t pCallback, bool bIOFailure)
	{
		_saveGameTask.SaveComplete();
	}

	public override void Award(int awardID)
	{
		if (Initialized)
		{
			SteamUserStats.SetAchievement(awardID.ToString());
			SteamUserStats.StoreStats();
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if ((ulong)_gameID == pCallback.m_nGameID)
		{
			if (EResult.k_EResultOK == pCallback.m_eResult)
			{
				Debug.Log("Received stats and achievements from Steam\n");
			}
			else
			{
				Debug.Log("RequestStats - failed, " + pCallback.m_eResult);
			}
		}
	}

	private void OnUserStatsStored(UserStatsStored_t pCallback)
	{
		if ((ulong)_gameID == pCallback.m_nGameID)
		{
			if (EResult.k_EResultOK == pCallback.m_eResult)
			{
				Debug.Log("StoreStats - success");
			}
			else if (EResult.k_EResultInvalidParam == pCallback.m_eResult)
			{
				Debug.Log("StoreStats - some failed to validate");
				OnUserStatsReceived(new UserStatsReceived_t
				{
					m_eResult = EResult.k_EResultOK,
					m_nGameID = (ulong)_gameID
				});
			}
			else
			{
				Debug.Log("StoreStats - failed, " + pCallback.m_eResult);
			}
		}
	}

	private void OnAchievementStored(UserAchievementStored_t pCallback)
	{
		if ((ulong)_gameID == pCallback.m_nGameID)
		{
			if (pCallback.m_nMaxProgress == 0)
			{
				Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' unlocked!");
				return;
			}
			Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' progress callback, (" + pCallback.m_nCurProgress + "," + pCallback.m_nMaxProgress + ")");
		}
	}
}
