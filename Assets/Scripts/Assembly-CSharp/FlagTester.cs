using System;
using UnityEngine;

public class FlagTester : MonoBehaviour
{
	[Serializable]
	private class FlagSet
	{
		[SerializeField]
		public string Description = string.Empty;

		[SerializeField]
		public StoryFlag StoryFlag;

		[SerializeField]
		public bool SetValue = true;
	}

	[SerializeField]
	private FlagSet[] _flagSets = new FlagSet[0];

	private void Update()
	{
		if (!SceneController.Initialized)
		{
			return;
		}
		Debug.LogWarning(string.Concat("FlagTester ", base.gameObject, " is enabled. Don't check this file in with it enabled!"));
		FlagSet[] flagSets = _flagSets;
		foreach (FlagSet flagSet in flagSets)
		{
			if ((bool)flagSet.StoryFlag)
			{
				flagSet.StoryFlag.Value = flagSet.SetValue;
			}
		}
		base.gameObject.SetActive(value: false);
	}
}
