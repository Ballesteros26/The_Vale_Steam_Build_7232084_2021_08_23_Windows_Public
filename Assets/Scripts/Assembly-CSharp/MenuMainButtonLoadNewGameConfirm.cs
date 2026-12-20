using UnityEngine;

public class MenuMainButtonLoadNewGameConfirm : MenuMainButtonLoad
{
	[SerializeField]
	private string _startLevel = "";

	[SerializeField]
	private CombatManager.Difficulties _difficulty;

	[SerializeField]
	private SoundEvent _confirmPrompt;

	protected override string LevelName => _startLevel;

	public override void Submit()
	{
		SoundManager.PlaySound(_confirmPrompt, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		PlatformManager.ClearSaveGame(fullClear: false);
		CombatManager.Difficulty = _difficulty;
		PlatformManager.SaveGame(_startLevel);
		LoadLevel();
	}
}
