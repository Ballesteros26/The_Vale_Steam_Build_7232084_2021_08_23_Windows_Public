using UnityEngine;

public class Zone : MonoBehaviour
{
	[SerializeField]
	private Collider _collider;

	public bool PlayerInside { get; protected set; }

	public Collider Collider => _collider;

	public void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			PlayerInside = true;
		}
	}

	public void OnTriggerExit(Collider col)
	{
		if (col.tag == "Player")
		{
			PlayerInside = false;
		}
	}
}
