using UnityEngine;

public class DisableForBuildMode : MonoBehaviour
{
	private enum eBuildMode
	{
		Development = 0,
		Ship = 1
	}

	[SerializeField]
	private eBuildMode _buildMode;

	private void OnEnable()
	{
		if (_buildMode != eBuildMode.Development && _buildMode == eBuildMode.Ship)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
