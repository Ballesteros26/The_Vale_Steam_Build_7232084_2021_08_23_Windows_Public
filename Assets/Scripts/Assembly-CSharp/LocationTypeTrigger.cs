using UnityEngine;

public class LocationTypeTrigger : MonoBehaviour
{
	[SerializeField]
	private LocationType _locationType;

	private void OnTriggerEnter(Collider other)
	{
		Character component = other.GetComponent<Character>();
		if ((bool)component)
		{
			component.SetLocationTypeOverride(_locationType);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Character component = other.GetComponent<Character>();
		if ((bool)component)
		{
			component.UnSetLocationTypeOverride();
		}
	}
}
