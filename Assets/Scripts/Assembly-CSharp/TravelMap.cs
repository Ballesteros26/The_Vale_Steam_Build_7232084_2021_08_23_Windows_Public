using UnityEngine;
using UnityEngine.InputSystem;

public class TravelMap : MonoBehaviour
{
	[SerializeField]
	private InputActionReference _inputActionReference;

	[SerializeField]
	private ControlType _playerControl = ControlType.Cinema;

	[SerializeField]
	private GameObject _setActiveObject;

	private void Update()
	{
		if (PlayerManager.ControlType == _playerControl && _inputActionReference.action.triggered)
		{
			_setActiveObject.SetActive(value: true);
		}
	}
}
