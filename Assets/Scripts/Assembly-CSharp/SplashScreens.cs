using System;
using System.Collections;
using UnityEngine;

public class SplashScreens : Manager<SplashScreens>
{
	[Serializable]
	private class SplashScreen
	{
		public CanvasGroup CanvasGroup;

		public float DisplayTime = 1f;
	}

	[SerializeField]
	private float _fadeTime = 1f;

	[SerializeField]
	private float _finalHoldTime = 0.5f;

	[SerializeField]
	private float _finalFadeTime = 2f;

	[SerializeField]
	private GameObject _canvas;

	[SerializeField]
	private CanvasGroup _backgroundCanvasGroup;

	[SerializeField]
	private SplashScreen[] _splashScreens = new SplashScreen[0];

	public static bool IsDisplaying { get; private set; }

	public static void DisplaySplashScreens()
	{
		Manager<SplashScreens>.Instance.StartCoroutine(Manager<SplashScreens>.Instance.ProcessSplashScreens());
	}

	private void Awake()
	{
		_canvas.SetActive(value: false);
	}

	private IEnumerator ProcessSplashScreens()
	{
		IsDisplaying = true;
		bool skipScreens = false;
		_canvas.SetActive(value: true);
		int numSplashScreens = _splashScreens.Length;
		if (!PlatformManager.ShouldShowAutosaveSpash())
		{
			numSplashScreens--;
		}
		float currentTime;
		for (int i = 0; i < numSplashScreens; i++)
		{
			float fadeOutStart = _splashScreens[i].DisplayTime - _fadeTime;
			AnimationCurve fadeCurve = new AnimationCurve();
			fadeCurve.AddKey(new Keyframe(0f, 0f));
			fadeCurve.AddKey(new Keyframe(_fadeTime, 1f));
			fadeCurve.AddKey(new Keyframe(fadeOutStart, 1f));
			fadeCurve.AddKey(new Keyframe(_splashScreens[i].DisplayTime, 0f));
			currentTime = 0f;
			while (currentTime < _splashScreens[i].DisplayTime)
			{
				_splashScreens[i].CanvasGroup.alpha = fadeCurve.Evaluate(currentTime);
				currentTime += Time.deltaTime;
				yield return null;
				if (i == numSplashScreens - 1 && currentTime >= fadeOutStart && SceneController.LevelLoading)
				{
					currentTime = fadeOutStart;
				}
				if (!SceneController.LevelLoading && !skipScreens)
				{
					if (InputManager.MenuShowSkip.triggered)
					{
						Hud.ShowSkip();
					}
					if (InputManager.MenuSkip.triggered)
					{
						skipScreens = true;
						currentTime = Mathf.Max(currentTime, fadeOutStart);
					}
				}
			}
			_splashScreens[i].CanvasGroup.alpha = 0f;
			if (skipScreens)
			{
				break;
			}
		}
		Hud.HideSkip();
		IsDisplaying = false;
		yield return new WaitForSeconds(_finalHoldTime);
		currentTime = 0f;
		while (currentTime < _finalFadeTime)
		{
			_backgroundCanvasGroup.alpha = Mathf.Lerp(1f, 0f, currentTime / _finalFadeTime);
			currentTime += Time.deltaTime;
			yield return null;
		}
		_canvas.SetActive(value: false);
	}
}
