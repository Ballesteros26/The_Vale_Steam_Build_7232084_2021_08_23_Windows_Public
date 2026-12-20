using UnityEngine;

[CreateAssetMenu(fileName = "MessageInfo.asset", menuName = "MessageInfo")]
public class MessageInfo : ScriptableObject
{
	public enum Priorities
	{
		Normal = 0,
		High = 1,
		Critical = 2
	}

	[SerializeField]
	private string _messageText = "";

	[SerializeField]
	private string _leftButtonText = "";

	[SerializeField]
	private string _rightButtonText = "";

	[SerializeField]
	private SoundEvent _messageAudio;

	[SerializeField]
	private Priorities _priority;

	public string MessageText => _messageText;

	public string LeftButtonText => _leftButtonText;

	public string RightButtonText => _rightButtonText;

	public SoundEvent MessageAudio => _messageAudio;

	public Priorities Priority => _priority;
}
