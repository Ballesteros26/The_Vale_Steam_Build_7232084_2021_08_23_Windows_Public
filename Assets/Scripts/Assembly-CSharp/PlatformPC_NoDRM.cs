using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class PlatformPC_NoDRM : PlatformPC
{
	private static string GameSaveDataDir => Environment.ExpandEnvironmentVariables("%USERPROFILE%\\Saved Games\\TheVale");

	private static string GameSaveDataFile => "TheVale.sav";

	private static string GameSaveDataPath => GameSaveDataDir + "/" + GameSaveDataFile;

	public override bool ActivatePlatform()
	{
		return false;
	}

	public static void LoadGameAsyncPC(LoadGameTask loadGameTask)
	{
		Manager<PlatformManager>.Instance.StartCoroutine(LoadGame(loadGameTask));
	}

	public static void SaveGameAsyncPC(SaveGameTask saveGameTask)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		if (!Directory.Exists(GameSaveDataDir))
		{
			Directory.CreateDirectory(GameSaveDataDir);
		}
		FileStream fileStream = File.Create(GameSaveDataPath);
		binaryFormatter.Serialize(fileStream, saveGameTask.buffer);
		fileStream.Close();
		saveGameTask.SaveComplete();
	}

	public override void LoadGameAsync(LoadGameTask loadGameTask)
	{
		LoadGameAsyncPC(loadGameTask);
	}

	private static IEnumerator LoadGame(LoadGameTask loadGameTask)
	{
		byte[] buffer = null;
		if (File.Exists(GameSaveDataPath))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(GameSaveDataPath, FileMode.Open);
			buffer = (byte[])binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
		}
		yield return null;
		loadGameTask.LoadComplete(buffer);
	}

	public override void SaveGameAsync(SaveGameTask saveGameTask)
	{
		SaveGameAsyncPC(saveGameTask);
	}
}
