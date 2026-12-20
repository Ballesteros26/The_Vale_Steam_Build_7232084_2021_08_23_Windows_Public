using UnityEngine;

public class DisableForGameMode : MonoBehaviour
{
	private enum eGameMode
	{
		FullGame = 0,
		Demo = 1
	}

	[SerializeField]
	private eGameMode _gameMode;

	private void OnEnable()
	{
		if (_gameMode == eGameMode.FullGame)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		_ = _gameMode;
		_ = 1;
	}
}
