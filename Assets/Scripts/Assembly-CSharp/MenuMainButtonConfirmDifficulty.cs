using TMPro;
using UnityEngine;

public class MenuMainButtonConfirmDifficulty : MenuMainButtonConfirm
{
	[SerializeField]
	private CombatManager.Difficulties _difficulty;

	[SerializeField]
	private TMP_Text _text;

	public override void Submit()
	{
		CombatManager.Difficulty = _difficulty;
		base.Submit();
	}

	private void OnEnable()
	{
		if (CombatManager.Difficulty == _difficulty)
		{
			_text.fontStyle = FontStyles.Bold;
		}
		else
		{
			_text.fontStyle = FontStyles.Normal;
		}
	}
}
