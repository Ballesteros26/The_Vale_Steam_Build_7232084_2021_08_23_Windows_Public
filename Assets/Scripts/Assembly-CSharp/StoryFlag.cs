using System;
using UnityEngine;

[CreateAssetMenu(fileName = "StoryFlag.asset", menuName = "Story Flag")]
public class StoryFlag : ScriptableObject
{
	[NonSerialized]
	private bool _value;

	public bool Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}
}
