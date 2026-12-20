using UnityEngine;

public class EventConfirmation : BaseEventLogic
{
	[SerializeField]
	private InputPriority _inputPriority = InputPriority.Game;

	[SerializeField]
	private SoundEvent _confirmSound;

	[SerializeField]
	private GameObject _confirmObject;

	[SerializeField]
	private SoundEvent _cancelSound;

	[SerializeField]
	private GameObject _cancelObject;

	[SerializeField]
	private DialogueLine _introDialogue;

	protected override void EventStart()
	{
		base.EventStart();
		if (_introDialogue.soundEvent != null)
		{
			_introDialogue.PlayLine(GetInstanceID());
		}
	}

	protected override void EventUpdate()
	{
		if (InputManager.PriorityActive(_inputPriority) && InputManager.MenuConfirm.triggered)
		{
			if ((bool)_confirmObject)
			{
				_confirmObject.SetActive(value: true);
			}
			if ((bool)_confirmSound)
			{
				SoundManager.PlaySound(_confirmSound, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			}
			ConfirmationFinished();
		}
		else if (InputManager.PriorityActive(_inputPriority) && InputManager.MenuCancel.triggered)
		{
			if ((bool)_cancelObject)
			{
				_cancelObject.SetActive(value: true);
			}
			if ((bool)_cancelSound)
			{
				SoundManager.PlaySound(_cancelSound, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			}
			ConfirmationFinished();
		}
	}

	private void ConfirmationFinished()
	{
		if (_introDialogue.soundEvent != null)
		{
			_introDialogue.StopLine(GetInstanceID());
		}
		eventManager.EventComplete();
	}
}
