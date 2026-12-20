using System;
using UnityEngine;

public class EventEnableDisableBasedOnIfElseConditions : BaseEventLogic
{
	[Serializable]
	public class Condition
	{
		public StoryFlag Flag;

		public bool CompareValue;
	}

	[Serializable]
	public class Branch
	{
		public GameObject[] _enableGameObjects = new GameObject[0];

		public GameObject[] _disableGameObjects = new GameObject[0];
	}

	[Serializable]
	public class ConditionalBranch : Branch
	{
		public Condition[] _conditions;
	}

	[SerializeField]
	private ConditionalBranch _ifBranch = new ConditionalBranch();

	[SerializeField]
	private ConditionalBranch[] _elseIfBranches = new ConditionalBranch[0];

	[SerializeField]
	private Branch _elseBranch = new Branch();

	protected override void EventStart()
	{
		bool flag = false;
		if (TestAndExecuteBranch(_ifBranch))
		{
			flag = true;
		}
		if (!flag)
		{
			ConditionalBranch[] elseIfBranches = _elseIfBranches;
			foreach (ConditionalBranch branch in elseIfBranches)
			{
				if (TestAndExecuteBranch(branch))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			ExecuteBranch(_elseBranch);
		}
		eventManager.EventComplete();
	}

	private bool TestAndExecuteBranch(ConditionalBranch branch)
	{
		bool flag = true;
		if (branch._conditions.Length == 0)
		{
			flag = false;
		}
		else
		{
			Condition[] conditions = branch._conditions;
			foreach (Condition condition in conditions)
			{
				if (!condition.Flag || ((bool)condition.Flag && condition.Flag.Value != condition.CompareValue))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			ExecuteBranch(branch);
		}
		return flag;
	}

	private void ExecuteBranch(Branch branch)
	{
		GameObject[] enableGameObjects = branch._enableGameObjects;
		foreach (GameObject gameObject in enableGameObjects)
		{
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: true);
			}
		}
		enableGameObjects = branch._disableGameObjects;
		foreach (GameObject gameObject2 in enableGameObjects)
		{
			if ((bool)gameObject2)
			{
				gameObject2.SetActive(value: false);
			}
		}
	}
}
