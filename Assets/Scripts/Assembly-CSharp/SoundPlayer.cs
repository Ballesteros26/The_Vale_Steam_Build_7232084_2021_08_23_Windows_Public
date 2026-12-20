using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
	public float delayBeforePlay = 1f;

	private bool soundPlayed;

	public SoundEvent soundEvent;

	private void Update()
	{
		delayBeforePlay -= Time.deltaTime;
		if ((delayBeforePlay <= 0f) & !soundPlayed)
		{
			soundPlayed = true;
			SoundManager.PlaySound(soundEvent, GetInstanceID(), base.transform);
		}
	}
}
