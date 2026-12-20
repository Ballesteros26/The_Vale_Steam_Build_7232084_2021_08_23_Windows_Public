using System;
using System.Collections;
using UnityEngine;

public class NPC : Character
{
	[SerializeField]
	private Collider _collider;

	[Header("Sound Sources")]
	[SerializeField]
	private Transform _head;

	[SerializeField]
	private Transform _feet;

	[Header("MovementSpeed")]
	[SerializeField]
	[EnumArray(typeof(eMoveType))]
	private float[] _moveSpeeds = new float[0];

	[SerializeField]
	private float _acceleration = 0.5f;

	private float destinationThreshold = 0.1f;

	[SerializeField]
	private MovementSet _movementSet;

	[Header("Armour")]
	[SerializeField]
	private Armour _armourSet;

	private Coroutine _movingRoutine;

	public override eFaction Faction => eFaction.Player;

	public override VoiceSet VoiceSet => null;

	public override Transform Head => _head;

	public override Transform Body => null;

	public override Transform Feet => _feet;

	public override Transform Impact => null;

	public override MovementSet MovementSet => _movementSet;

	public override Armour ArmourSet => _armourSet;

	protected override void CharacterAwake()
	{
		base.CharacterAwake();
		CombatManager.OnCombatStart = (Action)Delegate.Combine(CombatManager.OnCombatStart, new Action(OnCombatStart));
		CombatManager.OnCombatEnd = (Action)Delegate.Combine(CombatManager.OnCombatEnd, new Action(OnCombatEnd));
	}

	protected override void CharacterDestroy()
	{
		base.CharacterDestroy();
		CombatManager.OnCombatStart = (Action)Delegate.Remove(CombatManager.OnCombatStart, new Action(OnCombatStart));
		CombatManager.OnCombatEnd = (Action)Delegate.Remove(CombatManager.OnCombatEnd, new Action(OnCombatEnd));
	}

	public void MoveToPostion(Vector3 destination, eMoveType moveType, bool useSmoothStep)
	{
		if (_movingRoutine != null)
		{
			StopCoroutine(_movingRoutine);
		}
		_movingRoutine = StartCoroutine(MoveToPosition(destination, moveType, useSmoothStep));
	}

	private IEnumerator MoveToPosition(Vector3 destination, eMoveType moveType, bool useSmoothStep)
	{
		_moveType = moveType;
		float speed = _moveSpeeds[(int)moveType];
		_ = (destination - base.transform.position).normalized;
		float stopDistance = Mathf.Sqrt(_moveSpeeds[(int)moveType]) / (2f * _acceleration);
		float currentSpeed = 0f;
		if (Vector3.Distance(base.transform.position, destination) < stopDistance * 2f)
		{
			useSmoothStep = false;
		}
		while (true)
		{
			float num = Vector3.Distance(base.transform.position, destination);
			if (num < destinationThreshold)
			{
				break;
			}
			currentSpeed = ((!useSmoothStep) ? speed : ((!(num <= stopDistance)) ? Mathf.Clamp(currentSpeed + _acceleration * Time.deltaTime, 0f, speed) : Mathf.Clamp(currentSpeed - _acceleration * Time.deltaTime, 0f, speed)));
			Vector3 position = Vector3.MoveTowards(base.transform.position, destination, currentSpeed * Time.deltaTime);
			base.transform.position = position;
			yield return null;
		}
		_movingRoutine = null;
	}

	private void OnCombatStart()
	{
		if ((bool)_collider)
		{
			_collider.enabled = false;
		}
	}

	private void OnCombatEnd()
	{
		if ((bool)_collider)
		{
			_collider.enabled = true;
		}
	}
}
