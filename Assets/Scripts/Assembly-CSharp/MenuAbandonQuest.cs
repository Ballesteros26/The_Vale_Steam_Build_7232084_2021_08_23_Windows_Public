using UnityEngine;

public class MenuAbandonQuest : MonoBehaviour
{
	private void OnEnable()
	{
		SceneController.LoadScene(GameManager.HubData.HubSceneName);
		MenuCharacter.CloseMenu();
	}
}
