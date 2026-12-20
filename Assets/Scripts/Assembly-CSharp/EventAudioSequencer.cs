using UnityEngine;

public class EventAudioSequencer : BaseEventLogic
{
	[SerializeField]
	private Sequence[] size = new Sequence[0];

	private int _sequenceIndex;

	private float _sequenceTimer;

	private float _sequenceDuration;

	private bool _sequencerPlaying;

	protected override void EventOnEnable()
	{
		if (_sequencerPlaying)
		{
			GameManager.SequencerCount++;
		}
	}

	protected override void EventOnDisable()
	{
		if (_sequencerPlaying)
		{
			GameManager.SequencerCount--;
		}
	}

	protected override void EventStart()
	{
		if (size.Length != 0)
		{
			GameManager.SequencerCount++;
			_sequenceIndex = 0;
			_sequenceTimer = 0f;
			_sequenceDuration = 0f;
			_sequencerPlaying = true;
			size[_sequenceIndex].PlaySound(GetInstanceID());
		}
		else
		{
			eventManager.EventComplete();
		}
	}

	protected override void EventUpdate()
	{
		_sequenceTimer += Time.deltaTime;
		Sequence sequence = size[_sequenceIndex];
		if (_sequenceDuration == 0f)
		{
			if (!SoundManager.IsSoundPlaying(sequence.soundEvent, GetInstanceID()))
			{
				_sequenceDuration = _sequenceTimer;
			}
			else
			{
				_sequenceDuration = SoundManager.GetSoundDuration(sequence.soundEvent, GetInstanceID());
			}
		}
		if ((sequence.overrideSequence && _sequenceTimer >= sequence.overrideSequenceTime) || (!sequence.overrideSequence && _sequenceDuration != 0f && _sequenceTimer >= _sequenceDuration + sequence.postDelay))
		{
			_sequenceIndex++;
			if (_sequenceIndex >= size.Length)
			{
				GameManager.SequencerCount--;
				_sequencerPlaying = false;
				eventManager.EventComplete();
			}
			else
			{
				_sequenceTimer = 0f;
				_sequenceDuration = 0f;
				size[_sequenceIndex].PlaySound(GetInstanceID());
			}
		}
	}
}
