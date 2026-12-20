using System;
using System.Collections;
using UnityEngine;

public class MusicManager : Manager<MusicManager>
{
	[SerializeField]
	private float _mixerTransitionInTime = 1f;

	[SerializeField]
	private float _musicFadeInTime = 2f;

	[SerializeField]
	private float _sceneLoadedWaitTime = 0.5f;

	[SerializeField]
	private float _musicFadeOutStartTime = 1f;

	[SerializeField]
	private float _musicFadeOutTime = 2f;

	[SerializeField]
	private float _deathMusicFadeInTime;

	[SerializeField]
	[EnumArray(typeof(MusicTransitionList))]
	private SoundEvent[] _transitionSound = new SoundEvent[0];

	private SoundEvent _currentTransitionSound;

	private Coroutine _fadeOutRoutine;

	private bool _cancelFadeOutOverride;

	private float MusicFadeOutStartTime
	{
		get
		{
			if (!MusicFadeOutOverride)
			{
				return _musicFadeOutStartTime;
			}
			return MusicFadeOutOverride.MusicFadeStartTime;
		}
	}

	private float MusicFadeOutTime
	{
		get
		{
			if (!MusicFadeOutOverride)
			{
				return _musicFadeOutTime;
			}
			return MusicFadeOutOverride.MusicFadeTime;
		}
	}

	public static MusicFadeOutOverride MusicFadeOutOverride { get; set; }

	public static bool TransitionOutComplete { get; private set; }

	private void Awake()
	{
		SceneController.OnLevelLoaded = (Action)Delegate.Combine(SceneController.OnLevelLoaded, new Action(StopTransition));
	}

	public static void StartTransition(MusicTransitionList music, GameObject eventObject = null)
	{
		Manager<MusicManager>.Instance._currentTransitionSound = Manager<MusicManager>.Instance._transitionSound[(int)music];
		float fadeInTime = Manager<MusicManager>.Instance._musicFadeInTime;
		if (music == MusicTransitionList.SFX_transition_death)
		{
			fadeInTime = Manager<MusicManager>.Instance._deathMusicFadeInTime;
		}
		Manager<MusicManager>.Instance.StartCoroutine(Manager<MusicManager>.Instance.StartTransitionRoutine(fadeInTime, eventObject));
	}

	private IEnumerator StartTransitionRoutine(float fadeInTime, GameObject eventObject)
	{
		TransitionOutComplete = false;
		if ((bool)eventObject)
		{
			eventObject.SetActive(value: true);
		}
		if ((bool)_currentTransitionSound)
		{
			SoundManager.PlaySound(_currentTransitionSound, GetInstanceID(), base.transform, stopOnLoad: false);
			yield return new WaitForSeconds(fadeInTime);
		}
		if ((bool)eventObject)
		{
			while (eventObject.activeSelf)
			{
				yield return null;
			}
		}
		if (fadeInTime == 0f)
		{
			AkSoundEngine.SetState("MainMixerSnapshots", "TransitionInstant");
		}
		else
		{
			AkSoundEngine.SetState("MainMixerSnapshots", "TransitionDefault");
		}
		yield return new WaitForSeconds(_mixerTransitionInTime);
		TransitionOutComplete = true;
	}

	private void StopTransition()
	{
		StartCoroutine(StopTransitionRoutine());
	}

	private IEnumerator StopTransitionRoutine()
	{
		yield return new WaitForSeconds(_sceneLoadedWaitTime);
		if (!MusicFadeOutOverride || ((bool)MusicFadeOutOverride && !MusicFadeOutOverride.DisableStateTransition))
		{
			AkSoundEngine.SetState("MainMixerSnapshots", "Base");
		}
		if ((bool)_currentTransitionSound)
		{
			yield return new WaitForSeconds(MusicFadeOutStartTime);
			SoundManager.StopSound(_currentTransitionSound, GetInstanceID(), MusicFadeOutTime);
			_currentTransitionSound = null;
		}
	}
}
