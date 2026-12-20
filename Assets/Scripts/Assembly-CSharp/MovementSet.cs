using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Movement.asset", menuName = "MovementSet")]
public class MovementSet : ScriptableObject
{
	[EnumArray(typeof(LocationType))]
	public SoundEvent[] lightWalks;

	[EnumArray(typeof(LocationType))]
	public SoundEvent[] Walks;

	[EnumArray(typeof(LocationType))]
	public SoundEvent[] Runs;

	[EnumArray(typeof(LocationType))]
	public SoundEvent[] Turns;

	[EnumArray(typeof(LocationType))]
	public SoundEvent[] Deaths;

	[EnumArray(typeof(Boundary.eSurface))]
	public SoundEvent[] HitWalls;
}
