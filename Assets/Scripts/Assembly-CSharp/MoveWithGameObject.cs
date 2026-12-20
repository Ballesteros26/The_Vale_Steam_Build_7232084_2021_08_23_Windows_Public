using UnityEngine;

public class MoveWithGameObject : MonoBehaviour
{
	[SerializeField]
	private GameObject _object;

	[SerializeField]
	private bool _updatePosition = true;

	[SerializeField]
	private bool _updateRotation = true;

	private void LateUpdate()
	{
		if ((bool)_object)
		{
			if (_updatePosition)
			{
				base.transform.position = _object.transform.position;
			}
			if (_updateRotation)
			{
				base.transform.rotation = _object.transform.rotation;
			}
		}
	}
}
