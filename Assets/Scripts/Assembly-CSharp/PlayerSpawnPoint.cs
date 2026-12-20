using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
	[SerializeField]
	private LocationType _locationType;

	[SerializeField]
	private Hubs _hub;

	[SerializeField]
	private bool _isHub;

	[SerializeField]
	private bool _allowCharacterMenu = true;

	private void Awake()
	{
		GameManager.LocationType = _locationType;
		GameManager.Hub = _hub;
		GameManager.isHub = _isHub;
		GameManager.allowCharacterMenu = _allowCharacterMenu;
	}

	private void Start()
	{
		PlayerManager.Player.Teleport(base.transform.position, base.transform.rotation);
	}
}
