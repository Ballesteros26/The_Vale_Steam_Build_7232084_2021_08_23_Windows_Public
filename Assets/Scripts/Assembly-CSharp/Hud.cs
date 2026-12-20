using System;
using UnityEngine;

public class Hud : Manager<Hud>
{
	private enum FadeStates
	{
		FadeFromBlack = 0,
		FadeToBlack = 1
	}

	[Header("Fader")]
	[SerializeField]
	private CanvasGroup _faderCanvasGroup;

	private FadeStates _fadeState;

	private float[] _fadeAlphas = new float[2] { 0f, 1f };

	[SerializeField]
	[EnumArray(typeof(FadeStates))]
	private float[] _fadeDurations = new float[2] { 1f, 1f };

	[Header("Skip")]
	[SerializeField]
	private CanvasGroup _skipCanvasGroup;

	[SerializeField]
	private float _skipFadeTime = 1.5f;

	[Header("Saving")]
	[SerializeField]
	private CanvasGroup _savingCanvasGroup;

	private float _saveToAlpha;

	[SerializeField]
	private float _saveFadeOutTime = 1.5f;

	[Header("Loading")]
	[SerializeField]
	private CanvasGroup _loadingCanvasGroup;

	[Header("MessageBox")]
	[SerializeField]
	private MessageBox _messageBox;

	public static Action MessageBoxOpened { get; set; }

	public static Action MessageBoxClosed { get; set; }

	public static void FadeToBlack()
	{
		Manager<Hud>.Instance._fadeState = FadeStates.FadeToBlack;
	}

	public static void FadeFromBlack()
	{
		Manager<Hud>.Instance._fadeState = FadeStates.FadeFromBlack;
	}

	public static void ShowSkip()
	{
		Manager<Hud>.Instance._skipCanvasGroup.alpha = 1f;
	}

	public static void HideSkip()
	{
		Manager<Hud>.Instance._skipCanvasGroup.alpha = 0f;
	}

	public static void QueueMessageBox(MessageInfo msg, Action rightButtonCallback = null, Action leftButtonCallback = null)
	{
		if (msg == null)
		{
			Debug.LogWarning("Can't Queue Message with no MessageInfo");
		}
		else
		{
			Manager<Hud>.Instance._messageBox.QueueMessageBox(msg, rightButtonCallback, leftButtonCallback);
		}
	}

	public static bool IsMessageBoxOpen()
	{
		return Manager<Hud>.Instance._messageBox.IsMessageBoxOpen();
	}

	public static void SaveGameStart()
	{
		Manager<Hud>.Instance._savingCanvasGroup.alpha = 1f;
		Manager<Hud>.Instance._saveToAlpha = 1f;
	}

	public static void SaveGameFinish()
	{
		Manager<Hud>.Instance._saveToAlpha = 0f;
	}

	private void Start()
	{
		SceneController.OnLevelLoaded = (Action)Delegate.Combine(SceneController.OnLevelLoaded, new Action(OnLevelLoaded));
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	private void Update()
	{
		if (_faderCanvasGroup.alpha != _fadeAlphas[(int)_fadeState])
		{
			_faderCanvasGroup.alpha = Mathf.MoveTowards(_faderCanvasGroup.alpha, _fadeAlphas[(int)_fadeState], Time.deltaTime / _fadeDurations[(int)_fadeState]);
		}
		if (_savingCanvasGroup.alpha != _saveToAlpha)
		{
			_savingCanvasGroup.alpha = Mathf.MoveTowards(_savingCanvasGroup.alpha, _saveToAlpha, Time.unscaledDeltaTime / _saveFadeOutTime);
		}
		_skipCanvasGroup.alpha = Mathf.MoveTowards(_skipCanvasGroup.alpha, 0f, Time.deltaTime / _skipFadeTime);
	}

	private void OnLevelLoaded()
	{
		FadeFromBlack();
		_loadingCanvasGroup.alpha = 0f;
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		_fadeState = FadeStates.FadeToBlack;
		_faderCanvasGroup.alpha = 1f;
		_loadingCanvasGroup.alpha = 1f;
	}
}
