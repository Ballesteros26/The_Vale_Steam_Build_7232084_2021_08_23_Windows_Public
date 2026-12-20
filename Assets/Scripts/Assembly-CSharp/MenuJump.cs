using UnityEngine;

public class MenuJump : MonoBehaviour
{
	[SerializeField]
	private GameObject _headingButton;

	[SerializeField]
	private GameObject _levelButton;

	[SerializeField]
	private GameObject _heading;

	[SerializeField]
	private string[] _paths = new string[0];

	public GameObject HeadingButtonRef => _headingButton;

	public GameObject LevelButtonRef => _levelButton;

	public GameObject HeadingRef => _heading;

	public string[] Paths => _paths;
}
