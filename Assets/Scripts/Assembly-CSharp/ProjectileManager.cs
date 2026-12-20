using System;
using UnityEngine;

public class ProjectileManager : Manager<ProjectileManager>
{
	[SerializeField]
	private WeaponProjectile[] arrows = new WeaponProjectile[0];

	private void Awake()
	{
		SceneController.OnLevelLoading = (Action<LoadingEvent>)Delegate.Combine(SceneController.OnLevelLoading, new Action<LoadingEvent>(OnLevelLoading));
	}

	public static void UpdateAwareness(Character character)
	{
		for (int i = 0; i < Manager<ProjectileManager>.Instance.arrows.Length; i++)
		{
			if (Manager<ProjectileManager>.Instance.arrows[i].inUse)
			{
				Manager<ProjectileManager>.Instance.arrows[i].UpdateAwareness(character);
			}
		}
	}

	public static void ShootProjectile(Vector3 pos, Quaternion rot, Character owner, WeaponRangedStats stats, bool collide = true)
	{
		WeaponProjectile weaponProjectile = Manager<ProjectileManager>.Instance.PopArrow();
		if ((bool)weaponProjectile)
		{
			weaponProjectile.transform.position = pos;
			weaponProjectile.transform.rotation = rot;
			weaponProjectile.ShootProjectile(owner, stats, collide);
		}
		else
		{
			Debug.LogError("Can't get an arrow from the manager!");
		}
	}

	private WeaponProjectile PopArrow()
	{
		WeaponProjectile weaponProjectile = null;
		for (int i = 0; i < arrows.Length; i++)
		{
			if (!arrows[i].inUse)
			{
				weaponProjectile = arrows[i];
				weaponProjectile.inUse = true;
				break;
			}
		}
		return weaponProjectile;
	}

	private void OnLevelLoading(LoadingEvent loadingEvent)
	{
		for (int i = 0; i < Manager<ProjectileManager>.Instance.arrows.Length; i++)
		{
			if (!Manager<ProjectileManager>.Instance.arrows[i].inUse)
			{
				Manager<ProjectileManager>.Instance.arrows[i].ResetProjectile();
			}
		}
	}
}
