using UnityEngine;

[CreateAssetMenu(fileName = "ForceFeedback.asset", menuName = "Force Feedback")]
public class ForceFeedback : ScriptableObject
{
	[SerializeField]
	private AnimationCurve _feedbackCurve = new AnimationCurve();

	[SerializeField]
	private bool _loop;

	public float EndTime => _feedbackCurve.keys[_feedbackCurve.length - 1].time;

	public bool Loop => _loop;

	public float Intensity(float time)
	{
		return _feedbackCurve.Evaluate(time);
	}
}
