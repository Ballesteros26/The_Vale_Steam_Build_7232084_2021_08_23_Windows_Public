using UnityEngine;

public class EventManualSave : BaseEventLogic
{
	private bool saveCalled;

	protected override void EventStart()
	{
		base.EventStart();
		saveCalled = true;
		Debug.Log("Save started");
		PlatformManager.SaveGame(SceneController.CurrentLevel);
	}

	protected override void EventUpdate()
	{
		if (!PlatformManager.Saving && saveCalled)
		{
			saveCalled = false;
			Debug.Log("Save done");
			eventManager.EventComplete();
		}
	}
}
