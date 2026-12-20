using UnityEngine;

public class MenuMainButtonDisableEnable : MenuMainButton
{
	[SerializeField]
	private GameObject _enable;

	[SerializeField]
	private GameObject _disable;

	public override void Submit()
	{
		if ((bool)_disable)
		{
			_disable.SetActive(value: false);
		}
		if ((bool)_enable)
		{
			_enable.SetActive(value: true);
		}
	}
}
