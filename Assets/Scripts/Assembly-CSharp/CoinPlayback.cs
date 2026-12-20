using System;
using System.Collections;
using UnityEngine;

public class CoinPlayback : MonoBehaviour
{
	[SerializeField]
	private CoinTable _coinTable;

	[SerializeField]
	private Player.eSoundSources _soundSource = Player.eSoundSources.FrontRight;

	private SoundEvent _current;

	public bool Playing { get; private set; }

	public void PlayCoin(int coin, SoundEvent context = null, Action completeEvent = null)
	{
		Stop();
		StartCoroutine(PlayRoutine(coin, context, completeEvent));
	}

	public void PlayPlayerCoin(SoundEvent context = null, Action completeEvent = null)
	{
		Stop();
		StartCoroutine(PlayRoutine(PlayerManager.Player.Coin, context, completeEvent));
	}

	public void Stop()
	{
		StopAllCoroutines();
		if ((bool)_current)
		{
			SoundManager.StopSound(_current, GetInstanceID());
			_current = null;
		}
		Playing = false;
	}

	private IEnumerator PlayRoutine(int coin, SoundEvent context, Action completeEvent)
	{
		Playing = true;
		Transform source = PlayerManager.Player.SoundSource(_soundSource);
		yield return StartCoroutine(PlayAudioRoutine(context, source));
		if (coin == 0)
		{
			yield return StartCoroutine(PlayAudioRoutine(_coinTable.GetZero(), source));
		}
		else
		{
			yield return StartCoroutine(PlayAudioRoutine(_coinTable.GetThousands(coin), source));
			yield return StartCoroutine(PlayAudioRoutine(_coinTable.GetHundreds(coin), source));
			yield return StartCoroutine(PlayAudioRoutine(_coinTable.GetTens(coin), source));
		}
		completeEvent?.Invoke();
		_current = null;
		Playing = false;
	}

	private IEnumerator PlayAudioRoutine(SoundEvent audio, Transform source)
	{
		_current = audio;
		if ((bool)_current)
		{
			SoundManager.PlaySound(_current, GetInstanceID(), source);
			while (SoundManager.IsSoundPlaying(_current, GetInstanceID()))
			{
				yield return null;
			}
		}
	}
}
