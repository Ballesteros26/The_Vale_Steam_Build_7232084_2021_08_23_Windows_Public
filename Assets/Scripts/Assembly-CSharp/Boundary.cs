using UnityEngine;

public class Boundary : MonoBehaviour
{
	public enum eSurface
	{
		Wood = 0,
		Bush = 1,
		Water = 2,
		Stone = 3
	}

	[SerializeField]
	private eSurface _surface;

	public eSurface Surface => _surface;
}
