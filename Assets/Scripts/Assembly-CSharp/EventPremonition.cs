using UnityEngine;

public class EventPremonition : BaseEventLogic
{
	[Header("Enable Game Objects")]
	[SerializeField]
	private GameObject _playGameObject;

	[SerializeField]
	private GameObject _replayGameObject;

	[SerializeField]
	private GameObject[] _replayStageGameObjects = new GameObject[0];

	[Header("Editor Overrides")]
	[SerializeField]
	private bool _editorUseReplay;

	[SerializeField]
	private int _editorReplayStage;

	protected override void EventStart()
	{
		if (Application.isEditor && _editorUseReplay)
		{
			Debug.LogWarning("Using editor replay. Make sure this is eventually turned off.");
			if ((bool)_replayGameObject)
			{
				_replayGameObject.SetActive(value: true);
			}
			else if ((bool)_replayStageGameObjects[_editorReplayStage])
			{
				_replayStageGameObjects[_editorReplayStage].SetActive(value: true);
			}
		}
		else if (GameManager.UsePremonition)
		{
			if ((bool)_replayGameObject)
			{
				_replayGameObject.SetActive(value: true);
			}
			else if ((bool)_replayStageGameObjects[GameManager.PremonitionStage])
			{
				_replayStageGameObjects[GameManager.PremonitionStage].SetActive(value: true);
			}
		}
		else if ((bool)_playGameObject)
		{
			_playGameObject.SetActive(value: true);
		}
		eventManager.EventComplete();
	}
}
