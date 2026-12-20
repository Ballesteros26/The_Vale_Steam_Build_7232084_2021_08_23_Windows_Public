using UnityEngine;
using UnityEngine.InputSystem;

public class EnableObjectsOnInput : MonoBehaviour
{
	private enum InputTypes
	{
		Button = 0,
		Axis = 1,
		TwoAxis = 2
	}

	[SerializeField]
	private InputActionReference _inputActionReference;

	[SerializeField]
	private InputTypes _inputType;

	[SerializeField]
	private GameObject[] _objects = new GameObject[0];

	private void Update()
	{
		bool flag = false;
		if (_inputType == InputTypes.Button)
		{
			if (_inputActionReference.action.triggered)
			{
				flag = true;
			}
		}
		else if (_inputType == InputTypes.Axis)
		{
			if (Mathf.Abs(_inputActionReference.action.ReadValue<float>()) > 0f)
			{
				flag = true;
			}
		}
		else if (_inputType == InputTypes.TwoAxis && _inputActionReference.action.ReadValue<Vector2>().magnitude > 0f)
		{
			flag = true;
		}
		if (flag)
		{
			for (int i = 0; i < _objects.Length; i++)
			{
				_objects[i].SetActive(value: true);
			}
		}
	}
}
