using System;

public class LoadGameTask
{
	public Action loadGameDone;

	public void LoadComplete(byte[] buffer)
	{
		PlatformManager.LoadGameDone(buffer, loadGameDone);
		loadGameDone = null;
	}
}
