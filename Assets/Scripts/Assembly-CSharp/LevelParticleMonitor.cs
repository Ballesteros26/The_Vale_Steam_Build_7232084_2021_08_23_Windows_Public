using System;
using UnityEngine;

public class LevelParticleMonitor : MonoBehaviour
{
	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private string _animationName = "";

	private void Awake()
	{
		PlayerManager.OnPlayerEndDeath = (Action)Delegate.Combine(PlayerManager.OnPlayerEndDeath, new Action(DeathFadeOutParticles));
	}

	private void Destroy()
	{
		PlayerManager.OnPlayerEndDeath = (Action)Delegate.Remove(PlayerManager.OnPlayerEndDeath, new Action(DeathFadeOutParticles));
	}

	private void DeathFadeOutParticles()
	{
		FadeOutParticles();
	}

	public void FadeOutParticles(float maxFadeTime = 1f)
	{
		if ((bool)_animation)
		{
			if (string.IsNullOrEmpty(_animationName))
			{
				_animation.Play();
			}
			else
			{
				_animation.Play(_animationName);
			}
		}
	}
}
