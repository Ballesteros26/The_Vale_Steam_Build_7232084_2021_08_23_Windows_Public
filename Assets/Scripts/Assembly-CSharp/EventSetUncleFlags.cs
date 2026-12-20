using UnityEngine;

public class EventSetUncleFlags : BaseEventLogic
{
	[SerializeField]
	private Uncle _uncle;

	[SerializeField]
	private bool _allowPraise;

	[SerializeField]
	private bool _allowMissReact;

	[SerializeField]
	private bool _allowTooEarly;

	[SerializeField]
	private bool _allowTooLate;

	protected override void EventUpdate()
	{
		_uncle.AllowPraise = _allowPraise;
		_uncle.AllowMissReact = _allowMissReact;
		_uncle.AllowTooEarly = _allowTooEarly;
		_uncle.AllowTooLate = _allowTooLate;
		eventManager.EventComplete();
	}
}
