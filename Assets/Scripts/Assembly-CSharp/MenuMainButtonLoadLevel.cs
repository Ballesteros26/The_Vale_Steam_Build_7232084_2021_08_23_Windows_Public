using UnityEngine;

public class MenuMainButtonLoadLevel : MenuMainButtonLoad
{
	[SerializeField]
	private string _levelName = "";

	[SerializeField]
	private SoundEvent _confirmPrompt;

	protected override string LevelName => _levelName;

	public override void Submit()
	{
		SoundManager.PlaySound(_confirmPrompt, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		LoadLevel();
	}
}
