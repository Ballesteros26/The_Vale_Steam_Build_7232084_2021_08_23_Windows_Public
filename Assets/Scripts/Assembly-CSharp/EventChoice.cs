using System;
using UnityEngine;

public class EventChoice : BaseEventLogic
{
	[Serializable]
	private class ChoiceDialogue
	{
		public SoundEvent soundEvent;

		[SerializeField]
		private Player.eSoundSources soundOverride;

		[SerializeField]
		private Transform soundSource;

		public void PlayDialogue(int id)
		{
			if (soundOverride == Player.eSoundSources.None)
			{
				SoundManager.PlaySound(soundEvent, id, soundSource);
			}
			else
			{
				SoundManager.PlaySound(soundEvent, id, PlayerManager.Player.SoundSource(soundOverride));
			}
		}
	}

	[Serializable]
	private class Choice
	{
		public ChoiceDialogue[] dialogues = new ChoiceDialogue[0];

		public ChoiceDialogue secondaryDialogue;

		public ChoiceDialogue[] declineDialogues = new ChoiceDialogue[1];

		public ChoiceDialogue overridePrompt;

		public GameObject enableObject;

		public StoryFlag primaryPlayed;

		public StoryFlag storyFlag;

		public bool flagPlayCondition;

		public bool primaryDialogPlayed { get; set; }
	}

	private enum eChoiceState
	{
		IntroChoice = 0,
		NewChoice = 1,
		PlayingChoice = 2,
		PlayingPrompt = 3,
		Waiting = 4,
		PlayingDecline = 5
	}

	[Header("Intro")]
	[SerializeField]
	private DialogueLine _introDialogue;

	[Header("Choices")]
	[SerializeField]
	private Choice[] _choices = new Choice[0];

	[Header("Prompt")]
	[SerializeField]
	private ChoiceDialogue _prompt;

	[Header("Sound Effects")]
	[SerializeField]
	private SoundEvent _endOfListSoundEvent;

	[SerializeField]
	private SoundEvent _selectSoundEvent;

	[Header("Interrupt")]
	[SerializeField]
	private float _cancelFadeTime;

	[Header("Cancel")]
	[SerializeField]
	private GameObject _cancelObject;

	[SerializeField]
	private GameObject _noChoicesObject;

	private int _currentChoice = -1;

	private int _currentDialogue;

	private int _currentDeclineDialogue;

	private float _lastVertical;

	private float _cancelTimer;

	private eChoiceState _choiceState;

	private bool WaitingForChoice
	{
		get
		{
			if (_choiceState != eChoiceState.PlayingPrompt)
			{
				return _choiceState == eChoiceState.Waiting;
			}
			return true;
		}
	}

	protected override void EventStart()
	{
		base.EventStart();
		_currentChoice = -1;
		_currentDialogue = 0;
		_currentDeclineDialogue = 0;
		if (FindChoice(advance: true) == -1)
		{
			if ((bool)_noChoicesObject)
			{
				_noChoicesObject.SetActive(value: true);
				eventManager.EventComplete();
			}
		}
		else
		{
			if (_introDialogue.soundEvent != null)
			{
				_introDialogue.PlayLine(GetInstanceID());
			}
			_choiceState = eChoiceState.IntroChoice;
		}
	}

	protected override void EventUpdate()
	{
		if (!InputManager.PriorityActive(InputPriority.Game))
		{
			return;
		}
		_cancelTimer = Mathf.Max(_cancelTimer - Time.deltaTime, 0f);
		if (_currentChoice >= 0)
		{
			Choice choice = _choices[_currentChoice];
			if (_choiceState == eChoiceState.NewChoice)
			{
				if (choice.dialogues.Length != 0)
				{
					if (ShouldPlaySecondaryDialog(choice))
					{
						choice.secondaryDialogue.PlayDialogue(GetInstanceID());
					}
					else
					{
						choice.dialogues[0].PlayDialogue(GetInstanceID());
					}
					_choiceState = eChoiceState.PlayingChoice;
				}
				else if ((bool)_prompt.soundEvent || (bool)choice.overridePrompt.soundEvent)
				{
					if ((bool)choice.overridePrompt.soundEvent)
					{
						choice.overridePrompt.PlayDialogue(GetInstanceID());
					}
					else
					{
						_prompt.PlayDialogue(GetInstanceID());
					}
					_choiceState = eChoiceState.PlayingPrompt;
				}
				else
				{
					_choiceState = eChoiceState.Waiting;
				}
			}
			else if (_choiceState == eChoiceState.PlayingChoice)
			{
				bool flag = ShouldPlaySecondaryDialog(choice);
				if ((flag && !SoundManager.IsSoundPlaying(choice.secondaryDialogue.soundEvent, GetInstanceID())) || (!flag && !SoundManager.IsSoundPlaying(choice.dialogues[_currentDialogue].soundEvent, GetInstanceID())))
				{
					if (flag || _currentDialogue == choice.dialogues.Length - 1)
					{
						_choices[_currentChoice].primaryDialogPlayed = true;
						if ((bool)_choices[_currentChoice].primaryPlayed)
						{
							_choices[_currentChoice].primaryPlayed.Value = true;
						}
						if ((bool)_prompt.soundEvent || (bool)choice.overridePrompt.soundEvent)
						{
							if ((bool)choice.overridePrompt.soundEvent)
							{
								choice.overridePrompt.PlayDialogue(GetInstanceID());
							}
							else
							{
								_prompt.PlayDialogue(GetInstanceID());
							}
							_choiceState = eChoiceState.PlayingPrompt;
						}
						else
						{
							_choiceState = eChoiceState.Waiting;
						}
					}
					else
					{
						_currentDialogue++;
						choice.dialogues[_currentDialogue].PlayDialogue(GetInstanceID());
					}
				}
			}
			else if (_choiceState == eChoiceState.PlayingPrompt)
			{
				if ((bool)choice.overridePrompt.soundEvent)
				{
					if (!SoundManager.IsSoundPlaying(choice.overridePrompt.soundEvent, GetInstanceID()))
					{
						_choiceState = eChoiceState.Waiting;
					}
				}
				else if (!SoundManager.IsSoundPlaying(_prompt.soundEvent, GetInstanceID()))
				{
					_choiceState = eChoiceState.Waiting;
				}
			}
			else if (_choiceState == eChoiceState.PlayingDecline && !SoundManager.IsSoundPlaying(choice.declineDialogues[_currentDeclineDialogue].soundEvent, GetInstanceID()))
			{
				if (_currentDeclineDialogue == choice.declineDialogues.Length - 1)
				{
					if (_introDialogue.soundEvent != null)
					{
						_introDialogue.PlayLine(GetInstanceID());
					}
					_choiceState = eChoiceState.IntroChoice;
				}
				else
				{
					_currentDeclineDialogue++;
					choice.declineDialogues[_currentDeclineDialogue].PlayDialogue(GetInstanceID());
				}
			}
		}
		float num = 0f - InputManager.MenuVertical.ReadValue<float>();
		if (Mathf.Abs(num) > 0f && Mathf.Abs(_lastVertical) == 0f)
		{
			int num2 = FindChoice(num > 0f);
			if (num2 != -1)
			{
				if (_choiceState == eChoiceState.IntroChoice && (bool)_introDialogue.soundEvent && SoundManager.IsSoundPlaying(_introDialogue.soundEvent, GetInstanceID()))
				{
					_introDialogue.StopLine(GetInstanceID());
				}
				CancelChoiceAudio();
				_currentChoice = num2;
			}
			else
			{
				SoundManager.PlaySound(_endOfListSoundEvent, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			}
		}
		_lastVertical = num;
		if (WaitingForChoice && InputManager.MenuConfirm.triggered)
		{
			CancelChoiceAudio();
			SoundManager.PlaySound(_selectSoundEvent, GetInstanceID(), base.transform);
			_choices[_currentChoice].enableObject.SetActive(value: true);
			eventManager.EventComplete();
		}
		if (InputManager.MenuCancel.triggered)
		{
			if (WaitingForChoice)
			{
				CancelChoiceAudio();
				_choices[_currentChoice].declineDialogues[0].PlayDialogue(GetInstanceID());
				_choiceState = eChoiceState.PlayingDecline;
			}
			else if ((bool)_cancelObject)
			{
				CancelChoiceAudio();
				SoundManager.PlaySound(_selectSoundEvent, GetInstanceID(), base.transform);
				_cancelObject.SetActive(value: true);
				eventManager.EventComplete();
			}
		}
	}

	private void CancelChoiceAudio()
	{
		_introDialogue.StopLine(GetInstanceID());
		float fadeOutTime = _cancelFadeTime;
		if (_cancelTimer > 0f)
		{
			fadeOutTime = 0f;
		}
		if (_currentChoice >= 0)
		{
			if (_choices[_currentChoice].dialogues.Length != 0)
			{
				SoundManager.StopSound(_choices[_currentChoice].dialogues[_currentDialogue].soundEvent, GetInstanceID(), fadeOutTime);
			}
			SoundManager.StopSound(_choices[_currentChoice].secondaryDialogue.soundEvent, GetInstanceID(), fadeOutTime);
			if (_currentDeclineDialogue < _choices[_currentChoice].declineDialogues.Length)
			{
				SoundManager.StopSound(_choices[_currentChoice].declineDialogues[_currentDeclineDialogue].soundEvent, GetInstanceID(), fadeOutTime);
			}
			SoundManager.StopSound(_choices[_currentChoice].overridePrompt.soundEvent, GetInstanceID(), fadeOutTime);
		}
		SoundManager.StopSound(_prompt.soundEvent, GetInstanceID(), fadeOutTime);
		_choiceState = eChoiceState.NewChoice;
		_currentDialogue = 0;
		_currentDeclineDialogue = 0;
		_cancelTimer = _cancelFadeTime;
	}

	private int FindChoice(bool advance)
	{
		if (advance)
		{
			for (int i = _currentChoice + 1; i < _choices.Length; i++)
			{
				if (IsValidChoice(i))
				{
					return i;
				}
			}
		}
		else
		{
			for (int num = _currentChoice - 1; num >= 0; num--)
			{
				if (IsValidChoice(num))
				{
					return num;
				}
			}
		}
		return -1;
	}

	private bool IsValidChoice(int choice)
	{
		bool result = false;
		if (!_choices[choice].storyFlag)
		{
			result = true;
		}
		else if (_choices[choice].storyFlag.Value == _choices[choice].flagPlayCondition)
		{
			result = true;
		}
		return result;
	}

	private bool ShouldPlaySecondaryDialog(Choice choice)
	{
		bool result = false;
		if ((bool)choice.secondaryDialogue.soundEvent)
		{
			result = ((!choice.primaryPlayed) ? choice.primaryDialogPlayed : choice.primaryPlayed.Value);
		}
		return result;
	}
}
