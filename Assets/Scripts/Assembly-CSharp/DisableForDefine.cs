using UnityEngine;

public class DisableForDefine : MonoBehaviour
{
	[SerializeField]
	private bool _SHIP;

	[SerializeField]
	private bool _STEAM;

	[SerializeField]
	private bool _OCULUS;

	[SerializeField]
	private bool _DEMO_EXPO;

	[SerializeField]
	private bool _DEMO_STORE;

	private void OnEnable()
	{
		if (_SHIP)
		{
			base.gameObject.SetActive(value: false);
		}
		if (_STEAM)
		{
			base.gameObject.SetActive(value: false);
		}
		_ = _OCULUS;
		_ = _DEMO_EXPO;
		_ = _DEMO_STORE;
	}
}
