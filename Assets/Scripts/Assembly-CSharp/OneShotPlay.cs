using UnityEngine;

public class OneShotPlay : MonoBehaviour
{
	public SoundEvent soundEvent;

	public void Start()
	{
		SoundManager.PlaySound(soundEvent, GetInstanceID(), base.transform);
	}
}
