using System;
using UnityEngine;

public class EventQuestCompleteBrancher : BaseEventLogic
{
	[Serializable]
	public class Branch
	{
		public GameObject[] EnableObjects = new GameObject[0];

		public GameObject[] DisableObjects = new GameObject[0];
	}

	[Serializable]
	public class QuestCompleteBranch : Branch
	{
		public StoryFlag QuestCompleteFlag;
	}

	[SerializeField]
	private Branch _defaultBranch = new Branch();

	[SerializeField]
	private QuestCompleteBranch[] _questCompleteBranches = new QuestCompleteBranch[0];

	protected override void EventStart()
	{
		bool flag = true;
		QuestCompleteBranch[] questCompleteBranches = _questCompleteBranches;
		foreach (QuestCompleteBranch questCompleteBranch in questCompleteBranches)
		{
			if (questCompleteBranch.QuestCompleteFlag == PlayerManager.Player.QuestComplete)
			{
				UseBranch(questCompleteBranch);
				flag = false;
				break;
			}
		}
		if (flag)
		{
			UseBranch(_defaultBranch);
		}
		eventManager.EventComplete();
	}

	private void UseBranch(Branch branch)
	{
		GameObject[] enableObjects = branch.EnableObjects;
		for (int i = 0; i < enableObjects.Length; i++)
		{
			enableObjects[i].SetActive(value: true);
		}
		enableObjects = branch.DisableObjects;
		for (int i = 0; i < enableObjects.Length; i++)
		{
			enableObjects[i].SetActive(value: false);
		}
	}
}
