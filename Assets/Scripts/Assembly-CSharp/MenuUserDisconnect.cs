using UnityEngine;

public class MenuUserDisconnect : Manager<MenuUserDisconnect>
{
	[SerializeField]
	private GameObject _menuRoot;

	[SerializeField]
	private SoundEvent _openAudio;

	public static bool Opened { get; private set; }

	public static void OpenMenu()
	{
		if (!Opened)
		{
			Opened = true;
			MenuPause.OpenMenu();
			Transform transform = CameraManager.HeadMove.transform;
			Manager<MenuUserDisconnect>.Instance._menuRoot.transform.SetPositionAndRotation(transform.position, transform.rotation);
			InputManager.SetInputPriority(InputPriority.MessageBox);
			Manager<MenuUserDisconnect>.Instance._menuRoot.SetActive(value: true);
			SoundManager.PauseAllSounds(pause: true);
			SoundManager.PlaySound(Manager<MenuUserDisconnect>.Instance._openAudio, Manager<MenuUserDisconnect>.Instance.GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}

	public static void CloseMenu()
	{
		if (Opened)
		{
			Opened = false;
			InputManager.UnsetInputPriority(InputPriority.MessageBox);
			Manager<MenuUserDisconnect>.Instance._menuRoot.SetActive(value: false);
			SoundManager.StopSound(Manager<MenuUserDisconnect>.Instance._openAudio, Manager<MenuUserDisconnect>.Instance.GetInstanceID());
			SoundManager.PauseAllSounds(pause: false);
		}
	}

	private void Update()
	{
		if (Opened && PlatformManager.CheckForUserConnect())
		{
			CloseMenu();
		}
	}
}
