using System;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : Manager<SoundManager>
{
	[SerializeField]
	private bool _debugSoundCalls;

	[SerializeField]
	private AudioMixerGroup _defaultMixer;

	[SerializeField]
	private AudioWrapper[] _soundWrappers = new AudioWrapper[0];

	private float _masterVolume = 1f;

	public static float MasterVolume
	{
		get
		{
			return Manager<SoundManager>.Instance._masterVolume;
		}
		set
		{
			Manager<SoundManager>.Instance._masterVolume = Mathf.Max(0.2f, value);
			AkSoundEngine.SetRTPCValue("MasterVolume", Manager<SoundManager>.Instance._masterVolume);
		}
	}

	private void Awake()
	{
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	public static void PlaySound(SoundEvent se, int goID, Transform t, bool stopOnLoad = true, bool getDuration = false)
	{
		if (!se)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			AudioWrapper audioWrapper = Manager<SoundManager>.Instance._soundWrappers[i];
			if (!audioWrapper.gameObject.activeSelf && !audioWrapper.IsSoundPlaying())
			{
				audioWrapper.PlaySound(se, t, goID, Manager<SoundManager>.Instance._defaultMixer, stopOnLoad, getDuration);
				flag = true;
				DebugSoundCalls("PlaySound", se);
				break;
			}
		}
		if (!flag)
		{
			Debug.LogWarning("Could not play sound " + se.name + " because pool is full! " + Time.frameCount);
		}
	}

	public static bool IsSoundPlaying(SoundEvent se, int goID)
	{
		bool result = false;
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			AudioWrapper audioWrapper = Manager<SoundManager>.Instance._soundWrappers[i];
			if (audioWrapper.gameObject.activeSelf && audioWrapper.goID == goID && se == audioWrapper.SoundEvent)
			{
				result = audioWrapper.IsSoundPlaying();
				break;
			}
		}
		return result;
	}

	public static float GetSoundDuration(SoundEvent se, int goID)
	{
		float result = 0f;
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			if (Manager<SoundManager>.Instance._soundWrappers[i].gameObject.activeSelf && Manager<SoundManager>.Instance._soundWrappers[i].goID == goID && Manager<SoundManager>.Instance._soundWrappers[i].SoundEvent == se)
			{
				result = Manager<SoundManager>.Instance._soundWrappers[i].Duration;
				break;
			}
		}
		return result;
	}

	public static void StopSound(SoundEvent se, int goID, float fadeOutTime = 0f)
	{
		if (Manager<SoundManager>.IsQuitting)
		{
			return;
		}
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			AudioWrapper audioWrapper = Manager<SoundManager>.Instance._soundWrappers[i];
			if (audioWrapper.gameObject.activeSelf && audioWrapper.goID == goID && audioWrapper.SoundEvent == se)
			{
				audioWrapper.StopSound(fadeOutTime);
				DebugSoundCalls("StopSound", se);
				break;
			}
		}
	}

	public static void PauseAllSounds(bool pause)
	{
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			if (Manager<SoundManager>.Instance._soundWrappers[i].IsSoundPlaying())
			{
				if (pause)
				{
					Manager<SoundManager>.Instance._soundWrappers[i].PauseSound();
				}
				else
				{
					Manager<SoundManager>.Instance._soundWrappers[i].ResumeSound();
				}
			}
		}
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		for (int i = 0; i < Manager<SoundManager>.Instance._soundWrappers.Length; i++)
		{
			if (Manager<SoundManager>.Instance._soundWrappers[i].StopOnLoad)
			{
				Manager<SoundManager>.Instance._soundWrappers[i].StopSound();
			}
		}
	}

	private static void DebugSoundCalls(string callType, SoundEvent se)
	{
		if (Manager<SoundManager>.Instance._debugSoundCalls)
		{
			Debug.Log("SoundManager - " + callType + ": " + se.name + " time " + Time.time + " frame " + Time.frameCount);
		}
	}
}
