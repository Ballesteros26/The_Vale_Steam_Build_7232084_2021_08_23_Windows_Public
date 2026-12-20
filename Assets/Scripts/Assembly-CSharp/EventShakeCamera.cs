using UnityEngine;

public class EventShakeCamera : BaseEventLogic
{
	[SerializeField]
	private float _shakeIntensity;

	[SerializeField]
	private float _shakeTime;

	[SerializeField]
	private float _shakeBlendTime;

	protected override void EventStart()
	{
		CameraManager.CameraShake(_shakeIntensity, _shakeTime, _shakeBlendTime);
		eventManager.EventComplete();
	}
}
