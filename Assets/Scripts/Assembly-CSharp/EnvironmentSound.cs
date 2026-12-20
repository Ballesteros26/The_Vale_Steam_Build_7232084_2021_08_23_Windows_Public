using UnityEngine;

public class EnvironmentSound : MonoBehaviour
{
	[SerializeField]
	private SoundEvent _sound;

	[SerializeField]
	private bool _playOnStart = true;

	private void Start()
	{
		if (_playOnStart)
		{
			SoundManager.PlaySound(_sound, GetInstanceID(), base.transform);
		}
	}

	public void PlaySound(float fadeTime = 0f)
	{
		if (!SoundManager.IsSoundPlaying(_sound, GetInstanceID()))
		{
			if (fadeTime != 0f)
			{
				Debug.LogWarning("We don't support fade in. Need to set it in the wwise play event and set this fade time to 0");
			}
			SoundManager.PlaySound(_sound, GetInstanceID(), base.transform);
		}
	}

	public void StopSound(float fadeTime = 0f)
	{
		SoundManager.StopSound(_sound, GetInstanceID(), fadeTime);
	}
}
