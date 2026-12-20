using UnityEngine;

public class MenuCoin : MonoBehaviour
{
	[SerializeField]
	private SoundEvent _context;

	[SerializeField]
	private GameObject _lastMenu;

	private void OnEnable()
	{
		PlayerManager.CoinPlayback.PlayPlayerCoin(_context, OnComplete);
	}

	private void OnComplete()
	{
		base.gameObject.SetActive(value: false);
		_lastMenu.SetActive(value: true);
	}
}
