using UnityEngine;

public class MenuPause : Manager<MenuPause>
{
	[SerializeField]
	private GameObject _pauseMenu;

	[SerializeField]
	private Vector3 _menuOffset = Vector3.zero;

	[SerializeField]
	private GameObject _topMenu;

	[SerializeField]
	private GameObject[] _otherMenus = new GameObject[0];

	public static bool Paused { get; private set; }

	private void Update()
	{
		if (!InputManager.PriorityActive(InputPriority.Game) && !InputManager.PriorityActive(InputPriority.UI))
		{
			return;
		}
		if (InputManager.MenuPause.triggered)
		{
			if (Paused)
			{
				CloseMenu();
			}
			else
			{
				OpenMenu();
			}
		}
		else if (InputManager.MenuCancel.triggered && Paused && _topMenu.activeSelf)
		{
			CloseMenu();
		}
	}

	public static void OpenMenu()
	{
		if (!Paused && GameManager.GameState == GameManager.GameStates.InGame && !SceneController.LevelLoading && !MenuCharacter.Opened)
		{
			Transform transform = CameraManager.HeadMove.transform;
			Manager<MenuPause>.Instance._topMenu.SetActive(value: true);
			GameObject[] otherMenus = Manager<MenuPause>.Instance._otherMenus;
			for (int i = 0; i < otherMenus.Length; i++)
			{
				otherMenus[i].SetActive(value: false);
			}
			Paused = true;
			SoundManager.PauseAllSounds(pause: true);
			InputManager.StopRumble();
			InputManager.SetInputPriority(InputPriority.UI);
			Manager<MenuPause>.Instance._pauseMenu.transform.SetPositionAndRotation(transform.position + transform.rotation * Manager<MenuPause>.Instance._menuOffset, transform.rotation);
			Manager<MenuPause>.Instance._pauseMenu.SetActive(value: true);
			Time.timeScale = 0f;
		}
	}

	public static void CloseMenu()
	{
		if (Paused)
		{
			Paused = false;
			SoundManager.PauseAllSounds(pause: false);
			InputManager.UnsetInputPriority(InputPriority.UI);
			Manager<MenuPause>.Instance._pauseMenu.SetActive(value: false);
			Time.timeScale = 1f;
		}
	}
}
