using UnityEngine;

public class Horse : MonoBehaviour
{
	public SoundEvent soundEvent;

	private void Start()
	{
		SoundManager.PlaySound(soundEvent, GetInstanceID(), base.transform);
	}
}
