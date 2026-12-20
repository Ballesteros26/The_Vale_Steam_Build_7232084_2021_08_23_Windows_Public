public class SaveGameTask
{
	public byte[] buffer;

	public void SaveComplete()
	{
		PlatformManager.SaveGameDone();
		buffer = null;
	}
}
