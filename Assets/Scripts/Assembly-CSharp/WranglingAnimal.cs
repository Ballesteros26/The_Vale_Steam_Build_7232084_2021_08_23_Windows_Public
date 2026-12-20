public class WranglingAnimal : Animal
{
	protected override void AwarePlayerWalkedTooLong()
	{
		base.AwarePlayerWalkedTooLong();
		SetState(eAnimalState.Evade);
	}
}
