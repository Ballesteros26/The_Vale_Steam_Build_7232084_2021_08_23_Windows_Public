public class MenuMainButtonLoadContinue : MenuMainButtonLoad
{
	protected override string LevelName => PlatformManager.SaveDataLevel;

	private void OnEnable()
	{
		if (!PlatformManager.SaveDataExists || PlatformManager.SaveDataLevel == string.Empty)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public override void Submit()
	{
		PlatformManager.ConvertSaveToGame();
		base.Submit();
	}
}
