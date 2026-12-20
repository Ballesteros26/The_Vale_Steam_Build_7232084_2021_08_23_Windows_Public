using UnityEngine;

public class ActiveInactiveByStoryFlag : MonoBehaviour
{
	[SerializeField]
	private StoryFlag _storyFlag;

	[SerializeField]
	private bool _active = true;

	private void OnEnable()
	{
		if (_storyFlag.Value)
		{
			base.gameObject.SetActive(_active);
		}
		else
		{
			base.gameObject.SetActive(!_active);
		}
	}
}
