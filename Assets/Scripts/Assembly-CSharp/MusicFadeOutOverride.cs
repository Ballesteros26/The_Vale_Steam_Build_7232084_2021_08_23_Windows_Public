using UnityEngine;

public class MusicFadeOutOverride : MonoBehaviour
{
	[SerializeField]
	private float _musicFadeStartTime = 1f;

	[SerializeField]
	private float _musicFadeTime = 2f;

	[SerializeField]
	private bool _disableStateTransition;

	public float MusicFadeStartTime => _musicFadeStartTime;

	public float MusicFadeTime => _musicFadeTime;

	public bool DisableStateTransition => _disableStateTransition;

	private void Awake()
	{
		MusicManager.MusicFadeOutOverride = this;
	}

	private void OnDestroy()
	{
		MusicManager.MusicFadeOutOverride = null;
	}
}
