using UnityEngine;

public class EventSequencePuzzle : BaseEventLogic
{
	[SerializeField]
	private DummyCharacter[] _dummies = new DummyCharacter[0];

	[SerializeField]
	private DummyCharacter[] _dummySequence = new DummyCharacter[0];

	[SerializeField]
	private GameObject _activateOnSuccess;

	[SerializeField]
	private GameObject _activateOnFailure;

	private int _sequenceIndex;

	private bool _sequenceCorrectOrder = true;

	protected override void EventStart()
	{
		_sequenceIndex = 0;
		_sequenceCorrectOrder = true;
		ResetDummyDamage();
		if (_dummySequence.Length == 0)
		{
			Debug.LogWarning("EventSequencePuzzle has no sequences");
			eventManager.EventComplete();
		}
	}

	protected override void EventUpdate()
	{
		DummyCharacter damagedDummy = GetDamagedDummy();
		if (!damagedDummy)
		{
			return;
		}
		if (damagedDummy != _dummySequence[_sequenceIndex])
		{
			_sequenceCorrectOrder = false;
		}
		_sequenceIndex++;
		ResetDummyDamage();
		if (_sequenceIndex == _dummySequence.Length)
		{
			if (_sequenceCorrectOrder)
			{
				_activateOnSuccess?.SetActive(value: true);
			}
			else
			{
				_activateOnFailure?.SetActive(value: true);
			}
			eventManager.EventComplete();
		}
	}

	private void ResetDummyDamage()
	{
		DummyCharacter[] dummies = _dummies;
		for (int i = 0; i < dummies.Length; i++)
		{
			dummies[i].ResetDamage();
		}
	}

	private DummyCharacter GetDamagedDummy()
	{
		DummyCharacter result = null;
		DummyCharacter[] dummies = _dummies;
		foreach (DummyCharacter dummyCharacter in dummies)
		{
			if (dummyCharacter.Damage > 0)
			{
				result = dummyCharacter;
			}
		}
		return result;
	}
}
