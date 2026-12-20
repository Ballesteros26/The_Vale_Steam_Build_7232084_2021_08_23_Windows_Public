using UnityEngine;

public class EventAnimationPlayer : BaseEventLogic
{
	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private string _animationName = "";

	protected override void EventUpdate()
	{
		if ((bool)_animation)
		{
			if (string.IsNullOrEmpty(_animationName))
			{
				_animation.Play();
			}
			else
			{
				_animation.Play(_animationName);
			}
		}
		else
		{
			Debug.LogWarning("Missing reference to animation component");
		}
		eventManager.EventComplete();
	}
}
