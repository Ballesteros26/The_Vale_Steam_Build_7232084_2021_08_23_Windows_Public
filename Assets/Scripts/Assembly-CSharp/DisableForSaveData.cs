using UnityEngine;

public class DisableForSaveData : MonoBehaviour
{
	[SerializeField]
	private bool _saveDataExists;

	private bool SaveDataEmpty
	{
		get
		{
			if (PlatformManager.SaveDataExists)
			{
				return PlatformManager.SaveDataLevel == string.Empty;
			}
			return true;
		}
	}

	private void OnEnable()
	{
		if (_saveDataExists)
		{
			if (!SaveDataEmpty)
			{
				base.gameObject.SetActive(value: false);
			}
		}
		else if (SaveDataEmpty)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
