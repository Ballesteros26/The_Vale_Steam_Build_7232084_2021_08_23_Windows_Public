using UnityEngine;

public class EventWaitForCharacterDeath : BaseEventLogic
{
	[SerializeField]
	private Character[] _characters = new Character[0];

	protected override void EventUpdate()
	{
		bool flag = true;
		Character[] characters = _characters;
		foreach (Character character in characters)
		{
			if ((bool)character && !character.Dead)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			eventManager.EventComplete();
		}
	}
}
