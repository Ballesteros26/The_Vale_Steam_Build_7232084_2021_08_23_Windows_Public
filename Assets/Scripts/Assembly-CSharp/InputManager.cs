using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputManager : Manager<InputManager>
{
	[SerializeField]
	private EventSystem _eventSystem;

	private bool _useRumble = true;

	private ForceFeedback _oneShotFeedback;

	private float _oneShotForceFeedbackTime;

	private ForceFeedback _loopingFeedback;

	private float _loopingForceFeedbackTime;

	private int[] _inputPriorities = new int[Enum.GetNames(typeof(InputPriority)).Length];

	private Queue<int> _unsetPriorities = new Queue<int>();

	[SerializeField]
	private PlayerInput _playerInput;

	[Header("Player Actions")]
	[SerializeField]
	private InputActionReference _playerMove;

	[SerializeField]
	private InputActionReference _playerAttack;

	[SerializeField]
	private InputActionReference _playerRangedFire;

	[SerializeField]
	private InputActionReference _playerFireSword;

	[SerializeField]
	private InputActionReference _playerFireWall;

	[SerializeField]
	private InputActionReference _playerForceSneak;

	[Header("Menu Actions")]
	[SerializeField]
	private InputActionReference _menuConfirm;

	[SerializeField]
	private InputActionReference _menuCancel;

	[SerializeField]
	private InputActionReference _menuVertical;

	[SerializeField]
	private InputActionReference _menuPause;

	[SerializeField]
	private InputActionReference _menuCharacter;

	[SerializeField]
	private InputActionReference _menuJump;

	[SerializeField]
	private InputActionReference _menuSwitchProfile;

	[SerializeField]
	private InputActionReference _menuShowSkip;

	[SerializeField]
	private InputActionReference _menuSkip;

	[SerializeField]
	private InputActionReference _menuKeyboardEngage;

	[SerializeField]
	private InputActionReference _menuControllerEngage;

	public static EventSystem EventSystem => Manager<InputManager>.Instance._eventSystem;

	public static bool UseRumble
	{
		get
		{
			return Manager<InputManager>.Instance._useRumble;
		}
		set
		{
			Manager<InputManager>.Instance._useRumble = value;
		}
	}

	public static PlayerInput PlayerInput => Manager<InputManager>.Instance._playerInput;

	public static InputAction PlayerMove => Manager<InputManager>.Instance._playerMove.action;

	public static InputAction PlayerAttack => Manager<InputManager>.Instance._playerAttack.action;

	public static InputAction PlayerRangedFire => Manager<InputManager>.Instance._playerRangedFire.action;

	public static InputAction PlayerFireSword => Manager<InputManager>.Instance._playerFireSword.action;

	public static InputAction PlayerFireWall => Manager<InputManager>.Instance._playerFireWall.action;

	public static InputAction PlayerForceSneak => Manager<InputManager>.Instance._playerForceSneak.action;

	public static InputAction MenuConfirm => Manager<InputManager>.Instance._menuConfirm.action;

	public static InputAction MenuCancel => Manager<InputManager>.Instance._menuCancel.action;

	public static InputAction MenuVertical => Manager<InputManager>.Instance._menuVertical.action;

	public static InputAction MenuPause => Manager<InputManager>.Instance._menuPause.action;

	public static InputAction MenuCharacter => Manager<InputManager>.Instance._menuCharacter.action;

	public static InputAction MenuJump => Manager<InputManager>.Instance._menuJump.action;

	public static InputAction MenuSwitchProfile => Manager<InputManager>.Instance._menuSwitchProfile.action;

	public static InputAction MenuShowSkip => Manager<InputManager>.Instance._menuShowSkip.action;

	public static InputAction MenuSkip => Manager<InputManager>.Instance._menuSkip.action;

	public static InputAction MenuKeyboardEngage => Manager<InputManager>.Instance._menuKeyboardEngage.action;

	public static InputAction MenuControllerEngage => Manager<InputManager>.Instance._menuControllerEngage.action;

	public void Awake()
	{
		SetInputPriority(InputPriority.Game);
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	public void OnApplicationFocus(bool focus)
	{
		StopRumble();
	}

	private void OnDestroy()
	{
		StopRumble();
	}

	public static void SetInputPriority(InputPriority priority)
	{
		Manager<InputManager>.Instance._inputPriorities[(int)priority]++;
	}

	public static void UnsetInputPriority(InputPriority priority)
	{
		Manager<InputManager>.Instance._unsetPriorities.Enqueue((int)priority);
	}

	public static bool PriorityActive(InputPriority priority)
	{
		bool flag = true;
		if (Manager<InputManager>.Instance._inputPriorities[(int)priority] <= 0)
		{
			flag = false;
		}
		if (flag && priority != InputPriority.MessageBox)
		{
			for (int num = (int)(priority - 1); num >= 0; num--)
			{
				if (Manager<InputManager>.Instance._inputPriorities[num] > 0)
				{
					flag = false;
					break;
				}
			}
		}
		return flag;
	}

	public static void SetRumble(ForceFeedback feedback)
	{
		if (feedback.Loop)
		{
			Manager<InputManager>.Instance._loopingFeedback = feedback;
			Manager<InputManager>.Instance._loopingForceFeedbackTime = 0f;
		}
		else
		{
			Manager<InputManager>.Instance._oneShotFeedback = feedback;
			Manager<InputManager>.Instance._oneShotForceFeedbackTime = 0f;
		}
	}

	public static void StopRumble(ForceFeedback feedback = null)
	{
		if ((bool)feedback)
		{
			if (Manager<InputManager>.Instance._loopingFeedback == feedback)
			{
				Manager<InputManager>.Instance._loopingFeedback = null;
			}
			else if (Manager<InputManager>.Instance._oneShotFeedback == feedback)
			{
				Manager<InputManager>.Instance._oneShotFeedback = null;
			}
		}
		else
		{
			Manager<InputManager>.Instance._loopingFeedback = null;
			Manager<InputManager>.Instance._oneShotFeedback = null;
		}
		PlatformManager.SetVibration(0f);
	}

	public void Update()
	{
		while (_unsetPriorities.Count > 0)
		{
			int num = _unsetPriorities.Dequeue();
			_inputPriorities[num]--;
		}
		UpdateRumble(Time.deltaTime);
	}

	private void UpdateRumble(float timeElapsed)
	{
		float intensity = 0f;
		if ((bool)_loopingFeedback && UpdateForceFeedback(_loopingFeedback, timeElapsed, ref _loopingForceFeedbackTime, out intensity))
		{
			_loopingFeedback = null;
		}
		if ((bool)_oneShotFeedback && UpdateForceFeedback(_oneShotFeedback, timeElapsed, ref _oneShotForceFeedbackTime, out intensity))
		{
			_oneShotFeedback = null;
		}
		if (!_useRumble)
		{
			intensity = 0f;
		}
		PlatformManager.SetVibration(intensity);
	}

	private void OnPause(bool pause)
	{
		if (pause)
		{
			StopRumble();
		}
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		_oneShotFeedback = null;
		_loopingFeedback = null;
		StopRumble();
	}

	public static bool UpdateForceFeedback(ForceFeedback forceFeedback, float deltaTime, ref float forceFeedbackTime, out float intensity)
	{
		bool result = false;
		intensity = forceFeedback.Intensity(forceFeedbackTime);
		float endTime = forceFeedback.EndTime;
		if (forceFeedbackTime >= endTime)
		{
			if (forceFeedback.Loop)
			{
				forceFeedbackTime -= endTime;
			}
			else
			{
				result = true;
			}
		}
		forceFeedbackTime += deltaTime;
		return result;
	}
}
