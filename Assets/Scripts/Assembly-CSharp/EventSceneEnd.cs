using UnityEngine;

public class EventSceneEnd : BaseEventLogic
{
	private enum States
	{
		MusicTransition = 0,
		SaveGame = 1,
		LoadScene = 2
	}

	[Tooltip("Type the name of the scene you wish to load")]
	public string newSceneToLoad;

	[SerializeField]
	private bool _saveGame = true;

	[SerializeField]
	private MusicTransitionList _transitionMusic;

	[SerializeField]
	private GameObject _endEventObject;

	private States _eventSceneEndState;

	protected override void EventStart()
	{
		base.EventStart();
		_eventSceneEndState = States.MusicTransition;
		GameManager.DisableAbandonQuest = true;
		MusicManager.StartTransition(_transitionMusic, _endEventObject);
	}

	protected override void EventUpdate()
	{
		if (_eventSceneEndState == States.MusicTransition)
		{
			if (MusicManager.TransitionOutComplete)
			{
				Hud.FadeToBlack();
				_eventSceneEndState = States.SaveGame;
				if (_saveGame)
				{
					PlatformManager.SaveGame(newSceneToLoad);
				}
			}
		}
		else if (_eventSceneEndState == States.SaveGame && !PlatformManager.Saving)
		{
			_eventSceneEndState = States.LoadScene;
			SceneController.LoadScene(newSceneToLoad);
		}
	}
}
