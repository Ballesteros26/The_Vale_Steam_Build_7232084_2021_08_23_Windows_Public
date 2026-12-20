using System.Collections;
using UnityEngine;

public abstract class MenuMainButtonLoad : MenuMainButton
{
	[SerializeField]
	private MusicTransitionList _transitionMusic;

	[SerializeField]
	private CanvasGroup _canvas;

	[SerializeField]
	private EnvironmentSound _musicSound;

	protected abstract string LevelName { get; }

	public override void Submit()
	{
		LoadLevel();
	}

	protected void LoadLevel()
	{
		StartCoroutine(ProcessSubmit());
	}

	private IEnumerator ProcessSubmit()
	{
		_canvas.interactable = false;
		MusicManager.StartTransition(_transitionMusic);
		float timer = 2f;
		float totalTime = 2f;
		while (timer >= 0f)
		{
			_canvas.alpha = Mathf.Lerp(0f, 1f, timer / totalTime);
			yield return null;
			timer -= Time.deltaTime;
		}
		if ((bool)_musicSound)
		{
			_musicSound.StopSound(1f);
		}
		Hud.FadeToBlack();
		yield return new WaitForSeconds(1f);
		while (!MusicManager.TransitionOutComplete)
		{
			yield return null;
		}
		SceneController.LoadScene(LevelName);
	}
}
