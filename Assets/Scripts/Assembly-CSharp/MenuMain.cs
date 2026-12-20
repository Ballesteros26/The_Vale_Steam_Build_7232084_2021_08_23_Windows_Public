using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class MenuMain : MonoBehaviour
{
	private enum eMenus
	{
		Engagement = 0,
		Main = 1,
		Jump = 2
	}

	private eMenus _currentMenu;

	[Header("Menus")]
	[SerializeField]
	private CanvasGroup _engagementCanvas;

	[SerializeField]
	private CanvasGroup _mainCanvas;

	[SerializeField]
	private CanvasGroup _jumpCanvas;

	[SerializeField]
	private float _fadeTime = 1f;

	[SerializeField]
	private GameObject _introStart;

	[Header("Audio")]
	[SerializeField]
	private SoundEvent _engagementSound;

	[Header("User Info")]
	[SerializeField]
	private GameObject _userInfo;

	[SerializeField]
	private TMP_Text _userName;

	public bool AllowEngagement { get; set; }

	private void OnEnable()
	{
		GameManager.GameState = GameManager.GameStates.InMainMenu;
		GameManager.OnUserDisplayInfoChanged = (Action)Delegate.Combine(GameManager.OnUserDisplayInfoChanged, new Action(OnUserDisplayInfoChanged));
		GameManager.OnActiveUserChanged = (Action)Delegate.Combine(GameManager.OnActiveUserChanged, new Action(OnActiveUserChanged));
	}

	private void OnDisable()
	{
		PlatformManager.SetPresence("PresenceInGame");
		GameManager.GameState = GameManager.GameStates.InGame;
		GameManager.OnUserDisplayInfoChanged = (Action)Delegate.Remove(GameManager.OnUserDisplayInfoChanged, new Action(OnUserDisplayInfoChanged));
		GameManager.OnActiveUserChanged = (Action)Delegate.Remove(GameManager.OnActiveUserChanged, new Action(OnActiveUserChanged));
	}

	private void OnActiveUserChanged()
	{
		if (_currentMenu != eMenus.Engagement)
		{
			_mainCanvas.gameObject.SetActive(value: false);
			_jumpCanvas.gameObject.SetActive(value: false);
			if (GameManager.ActiveUser == -1)
			{
				StartCoroutine(ProcessEngagement());
			}
			else if (!PlatformManager.SaveDataExists)
			{
				PlatformManager.LoadSaveGame(LoadGameDone);
			}
		}
	}

	private void Start()
	{
		InputManager.SetInputPriority(InputPriority.UI);
		PlatformManager.SetPresence("PresenceInMenu");
		if (GameManager.ActiveUser == -1)
		{
			StartCoroutine(ProcessEngagement());
		}
		else if (!PlatformManager.SaveDataExists)
		{
			PlatformManager.LoadSaveGame(LoadGameDone);
		}
		else
		{
			LoadGameDone();
		}
	}

	private void OnDestroy()
	{
		InputManager.UnsetInputPriority(InputPriority.UI);
	}

	private void Update()
	{
		if (_currentMenu != eMenus.Engagement && InputManager.PriorityActive(InputPriority.UI) && InputManager.MenuSwitchProfile.triggered)
		{
			PlatformManager.RequestSignIn();
		}
	}

	private IEnumerator ProcessEngagement()
	{
		_currentMenu = eMenus.Engagement;
		if (SplashScreens.IsDisplaying)
		{
			AllowEngagement = false;
			while (SplashScreens.IsDisplaying)
			{
				yield return null;
			}
			if ((bool)_introStart)
			{
				_introStart.SetActive(value: true);
			}
			while (!AllowEngagement)
			{
				yield return null;
			}
		}
		SoundManager.PlaySound(_engagementSound, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		StartCoroutine(FadeCanvas(_engagementCanvas, fadeIn: true));
		while (GameManager.ActiveUser == -1)
		{
			if (!Hud.IsMessageBoxOpen())
			{
				PlatformManager.CheckForEngagement();
			}
			yield return null;
		}
		StartCoroutine(FadeCanvas(_engagementCanvas, fadeIn: false));
		PlatformManager.LoadSaveGame(LoadGameDone);
	}

	private void UpdateJumpMenu()
	{
		if (InputManager.MenuJump.triggered)
		{
			if (_currentMenu == eMenus.Main)
			{
				_mainCanvas.gameObject.SetActive(value: false);
				_jumpCanvas.gameObject.SetActive(value: true);
				_currentMenu = eMenus.Jump;
			}
			else if (_currentMenu == eMenus.Jump)
			{
				_jumpCanvas.gameObject.SetActive(value: false);
				_mainCanvas.gameObject.SetActive(value: true);
				_currentMenu = eMenus.Main;
			}
		}
	}

	private void LoadGameDone()
	{
		SoundManager.StopSound(_engagementSound, GetInstanceID());
		StartCoroutine(FadeCanvas(_mainCanvas, fadeIn: true));
		for (int i = 0; i < _mainCanvas.transform.childCount; i++)
		{
			_mainCanvas.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		GameObject gameObject = _mainCanvas.transform.GetChild(0).gameObject;
		gameObject.SetActive(value: true);
		for (int j = 0; j < gameObject.transform.childCount; j++)
		{
			gameObject.transform.GetChild(j).gameObject.SetActive(value: true);
		}
		_userName.text = PlatformManager.GetActiveUserName();
		_userInfo.SetActive(PlatformManager.ShouldDisplayUserInfo());
		_currentMenu = eMenus.Main;
	}

	private IEnumerator FadeCanvas(CanvasGroup canvas, bool fadeIn)
	{
		canvas.gameObject.SetActive(value: true);
		float time = _fadeTime;
		float fromAlpha = 1f;
		float toAlpha = 0f;
		if (fadeIn)
		{
			fromAlpha = 0f;
			toAlpha = 1f;
		}
		while (time >= 0f)
		{
			canvas.alpha = Mathf.Lerp(toAlpha, fromAlpha, time / _fadeTime);
			time -= Time.deltaTime;
			yield return null;
		}
		canvas.alpha = toAlpha;
		if (!fadeIn)
		{
			canvas.gameObject.SetActive(value: false);
		}
	}

	private void OnUserDisplayInfoChanged()
	{
		_userName.text = PlatformManager.GetActiveUserName();
	}
}
