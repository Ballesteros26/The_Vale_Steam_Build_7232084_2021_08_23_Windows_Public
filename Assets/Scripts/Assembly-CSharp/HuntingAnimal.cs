using UnityEngine;

public class HuntingAnimal : Animal
{
	[Header("Arrow")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _arrowNearEscapePct;

	protected override void AwarePlayerEnterFar()
	{
		base.AwarePlayerEnterFar();
		SetState(eAnimalState.Frozen);
	}

	protected override void AwarePlayerExitFar()
	{
		base.AwarePlayerExitFar();
		SetState(eAnimalState.Wander);
	}

	protected override void AwarePlayerEnterNear()
	{
		base.AwarePlayerEnterNear();
		SetState(eAnimalState.Escape);
	}

	protected override void AwarePlayerWalkedTooLong()
	{
		base.AwarePlayerWalkedTooLong();
		SetState(eAnimalState.Escape);
	}

	public override void AwareArrowExitNear()
	{
		base.AwareArrowExitNear();
		float num = Random.Range(0f, 1f);
		if (num >= 0f && num <= _arrowNearEscapePct)
		{
			SetState(eAnimalState.Escape);
		}
	}
}
