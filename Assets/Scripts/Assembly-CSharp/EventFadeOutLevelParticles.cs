using UnityEngine;

public class EventFadeOutLevelParticles : BaseEventLogic
{
	[SerializeField]
	private LevelParticleMonitor _levelParticleMonitor;

	[SerializeField]
	private float _maxFadeTime = 1f;

	protected override void EventStart()
	{
		if ((bool)_levelParticleMonitor)
		{
			_levelParticleMonitor.FadeOutParticles(_maxFadeTime);
		}
		eventManager.EventComplete();
	}
}
