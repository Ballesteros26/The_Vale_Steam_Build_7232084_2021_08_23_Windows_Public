using UnityEngine;

public class DisableForPlatform : MonoBehaviour
{
	[SerializeField]
	private ePlatform _platform;

	private void OnEnable()
	{
		if (PlatformManager.ActivePlatform == _platform)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
