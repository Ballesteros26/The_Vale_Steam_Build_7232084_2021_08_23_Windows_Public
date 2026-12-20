using UnityEngine;
using UnityEngine.Serialization;

public class RepeatingSound : MonoBehaviour
{
	[SerializeField]
	private SoundEvent _sound;

	[SerializeField]
	[FormerlySerializedAs("_delay")]
	private float _delayMin;

	[SerializeField]
	private float _delayMax;

	private float _timer;

	[SerializeField]
	private bool _allowPlaySound = true;

	private void Awake()
	{
		_timer = Random.Range(_delayMin, _delayMax);
	}

	private void Update()
	{
		if (_allowPlaySound && !IsSoundPlaying())
		{
			if (_timer <= 0f)
			{
				SoundManager.PlaySound(_sound, base.gameObject.GetInstanceID(), base.transform);
				_timer = Random.Range(_delayMin, _delayMax);
			}
			else
			{
				_timer -= Time.deltaTime;
			}
		}
	}

	public void StartSoundAgain()
	{
		_allowPlaySound = true;
		_timer = 0f;
	}

	public void StopSoundAfterFinish()
	{
		_allowPlaySound = false;
	}

	public void StopSoundImmediately()
	{
		SoundManager.StopSound(_sound, base.gameObject.GetInstanceID());
		_allowPlaySound = false;
	}

	public bool IsSoundPlaying()
	{
		return SoundManager.IsSoundPlaying(_sound, base.gameObject.GetInstanceID());
	}
}
