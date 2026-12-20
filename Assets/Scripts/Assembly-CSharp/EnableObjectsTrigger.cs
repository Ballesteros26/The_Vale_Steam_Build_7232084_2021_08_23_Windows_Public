using UnityEngine;

public class EnableObjectsTrigger : MonoBehaviour
{
	private enum eAction
	{
		Enable = 0,
		Disable = 1
	}

	[SerializeField]
	private eAction _action;

	[SerializeField]
	private GameObject[] _objects = new GameObject[0];

	[SerializeField]
	private bool _repeating = true;

	private bool _played;

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.tag == "Player") || (!_repeating && (_repeating || _played)))
		{
			return;
		}
		for (int i = 0; i < _objects.Length; i++)
		{
			if (_action == eAction.Enable)
			{
				_objects[i].SetActive(value: true);
			}
			else if (_action == eAction.Disable)
			{
				_objects[i].SetActive(value: false);
			}
		}
		_played = true;
	}
}
