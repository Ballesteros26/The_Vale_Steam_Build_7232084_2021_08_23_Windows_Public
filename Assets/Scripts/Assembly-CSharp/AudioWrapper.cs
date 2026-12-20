using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioWrapper : MonoBehaviour
{
	private enum eState
	{
		Inactive = 0,
		PlayDelay = 1,
		Playing = 2,
		StopFadeOut = 3
	}

	private eState _state;

	private bool _paused;

	private bool _endOfEventReached;

	private bool _getDuration;

	private Transform _followTransform;

	private uint _eventID;

	private float _timerDelayPlay;

	private float _timerFade;

	private List<SoundEnvironmentRoom> _rooms = new List<SoundEnvironmentRoom>(3);

	private readonly AkAuxSendArray _auxSendValues = new AkAuxSendArray();

	public SoundEvent SoundEvent { get; private set; }

	public int goID { get; private set; }

	public bool StopOnLoad { get; private set; }

	public float Duration { get; private set; }

	private void Awake()
	{
		AkSoundEngine.RegisterGameObj(base.gameObject, base.gameObject.name);
	}

	private void OnTriggerEnter(Collider other)
	{
		SoundEnvironmentRoom component = other.GetComponent<SoundEnvironmentRoom>();
		if ((bool)component && !_rooms.Contains(component))
		{
			_rooms.Add(component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		SoundEnvironmentRoom component = other.GetComponent<SoundEnvironmentRoom>();
		if ((bool)component)
		{
			_rooms.Remove(component);
		}
	}

	private void Update()
	{
		if (!SoundEvent || _state == eState.Inactive || _paused)
		{
			return;
		}
		if (_followTransform != null)
		{
			base.transform.position = _followTransform.position;
			_auxSendValues.Reset();
			foreach (SoundEnvironmentRoom room in _rooms)
			{
				_auxSendValues.Add(room.data.Id, 1f);
			}
			if (_auxSendValues.Count() > 0)
			{
				_auxSendValues.SetValues(base.gameObject);
			}
			AkSoundEngine.SetObjectPosition(base.gameObject, base.transform.position, base.transform.forward, base.transform.up);
		}
		if (_state == eState.PlayDelay)
		{
			_timerDelayPlay -= Time.deltaTime;
			if (_timerDelayPlay <= 0f)
			{
				uint num = 1u;
				if (_getDuration)
				{
					num |= 8;
				}
				_eventID = AkSoundEngine.PostEvent(SoundEvent.name, base.gameObject, num, CallbackFunction, null);
				if (_eventID == 0)
				{
					SetInactive();
				}
				else
				{
					_state = eState.Playing;
				}
			}
		}
		else if (_state == eState.Playing)
		{
			if (_endOfEventReached)
			{
				SetInactive();
			}
		}
		else if (_state == eState.StopFadeOut)
		{
			_timerFade -= Time.deltaTime;
			if (_timerFade <= 0f)
			{
				SetInactive();
			}
		}
	}

	public bool IsSoundPlaying()
	{
		if (_state == eState.Inactive)
		{
			return false;
		}
		return true;
	}

	public void PlaySound(SoundEvent soundEvent, Transform t, int id, AudioMixerGroup defaultMixer, bool stopOnLoad, bool getDuration)
	{
		_rooms.Clear();
		base.gameObject.SetActive(value: true);
		StopOnLoad = stopOnLoad;
		_timerDelayPlay = soundEvent.delaySound;
		_paused = false;
		_endOfEventReached = false;
		_getDuration = getDuration;
		_state = eState.PlayDelay;
		goID = id;
		Duration = 0f;
		SoundEvent = soundEvent;
		_followTransform = t;
		if (soundEvent.IsNarrator)
		{
			if (GameManager.InputMode == GameManager.InputModes.Keyboard)
			{
				AkSoundEngine.SetSwitch("InputMode", "Keyboard", base.gameObject);
			}
			else if (GameManager.InputMode == GameManager.InputModes.Controller)
			{
				AkSoundEngine.SetSwitch("InputMode", "Controller", base.gameObject);
			}
			if (PlatformManager.ActivePlatform == ePlatform.PC_NoDRM || PlatformManager.ActivePlatform == ePlatform.PC_Steam)
			{
				AkSoundEngine.SetSwitch("Platform", "PC", base.gameObject);
			}
			else if (PlatformManager.ActivePlatform == ePlatform.XBOX_ONE)
			{
				AkSoundEngine.SetSwitch("Platform", "Xbox", base.gameObject);
			}
		}
	}

	public void StopSound(float fadeOutTime = 0f)
	{
		if (fadeOutTime == 0f)
		{
			SetInactive();
			return;
		}
		_timerFade = fadeOutTime;
		_state = eState.StopFadeOut;
		AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Stop, _eventID, (int)fadeOutTime * 1000);
	}

	public void PauseSound()
	{
		AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Pause, _eventID);
		_paused = true;
	}

	public void ResumeSound()
	{
		AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Resume, _eventID);
		_paused = false;
	}

	private void SetInactive()
	{
		_state = eState.Inactive;
		SoundEvent = null;
		AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Stop, _eventID);
		_eventID = 0u;
		base.gameObject.SetActive(value: false);
	}

	private void CallbackFunction(object in_cookie, AkCallbackType in_type, object in_info)
	{
		switch (in_type)
		{
		case AkCallbackType.AK_Duration:
		{
			AkDurationCallbackInfo akDurationCallbackInfo = (AkDurationCallbackInfo)in_info;
			if (akDurationCallbackInfo.playingID == _eventID)
			{
				Duration = akDurationCallbackInfo.fDuration / 1000f;
			}
			break;
		}
		case AkCallbackType.AK_EndOfEvent:
			if (((AkEventCallbackInfo)in_info).playingID == _eventID)
			{
				_endOfEventReached = true;
			}
			break;
		}
	}
}
