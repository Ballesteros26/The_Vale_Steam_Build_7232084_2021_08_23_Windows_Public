public class UserStatsManager : Manager<UserStatsManager>
{
	public enum AwardIDs
	{
		AwardNone = 0,
		Blooded = 1,
		Trained = 2,
		BattleReady = 3,
		WellTraveled = 4,
		Hardened = 5,
		Befriended = 6,
		ChampionOfGreeley = 7,
		Hunter = 8,
		Adventurer = 9,
		Crowning = 10
	}

	public static void SetAward(AwardIDs awardID)
	{
		PlatformManager.Award((int)awardID);
	}
}
