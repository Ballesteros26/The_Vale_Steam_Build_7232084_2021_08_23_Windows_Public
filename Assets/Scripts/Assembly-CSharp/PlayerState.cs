using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
	protected Player _player;

	public virtual void Initialize(Player player)
	{
		_player = player;
	}

	public virtual void EnterState()
	{
	}

	public virtual void UpdateState()
	{
	}

	public virtual void ExitState()
	{
	}

	public virtual void NotifyHitOpponent()
	{
	}

	public virtual void NotifyBlocked()
	{
	}

	public virtual void NotifyGiveFullMana()
	{
	}

	public virtual void NotifyForceFlamingSwordSounds()
	{
	}

	public virtual void NotifyForceFlamingSword()
	{
	}
}
