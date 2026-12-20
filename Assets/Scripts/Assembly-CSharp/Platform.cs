using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Platform : MonoBehaviour
{
	public abstract bool ActivatePlatform();

	public virtual void PlatformStart()
	{
	}

	public virtual void PlatformUpdate()
	{
	}

	public virtual void PlatformDestroy()
	{
	}

	public virtual bool ShouldDisplayUserInfo()
	{
		return false;
	}

	public virtual bool ShouldShowAutosaveSpash()
	{
		return false;
	}

	public virtual string GetActiveUserName()
	{
		return string.Empty;
	}

	public virtual void RequestSignIn()
	{
	}

	public virtual void SetVibration(float intensity)
	{
		if (Gamepad.current != null)
		{
			Gamepad.current.SetMotorSpeeds(intensity, intensity);
		}
	}

	public virtual void SetPresence(string presenceId)
	{
	}

	public virtual bool IsControllerActive()
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			if (device is Joystick || device is Gamepad)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool ShouldPollForControllerLoss()
	{
		return true;
	}

	public virtual void CheckForEngagement()
	{
	}

	public virtual bool CheckForUserConnect()
	{
		return false;
	}

	public virtual void Award(int awardID)
	{
	}

	public virtual void LoadGameAsync(LoadGameTask loadGameTask)
	{
		loadGameTask.LoadComplete(null);
	}

	public virtual void SaveGameAsync(SaveGameTask saveGameTask)
	{
		saveGameTask.SaveComplete();
	}

	protected void LostFocus()
	{
		MenuPause.OpenMenu();
	}
}
