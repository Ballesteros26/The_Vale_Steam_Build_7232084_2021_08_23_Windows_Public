using UnityEngine;

[CreateAssetMenu(fileName = "Sound Event.asset", menuName = "Sound Event/Event")]
public class SoundEvent : ScriptableObject
{
	[SerializeField]
	private bool _isNarrator;

	[Tooltip("Play sound after this much time has passed")]
	public float delaySound;

	public bool IsNarrator => _isNarrator;
}
