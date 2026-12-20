using System.Collections;
using UnityEngine;

public class Mover : MonoBehaviour
{
	[SerializeField]
	private SoundEvent _sound;

	private Coroutine _movingRoutine;

	private float _fadeTime;

	public bool Moving => _movingRoutine != null;

	public void MoveToPostion(Vector3 destination, float moveSpeed, float fadeTime)
	{
		if (_movingRoutine != null)
		{
			StopCoroutine(_movingRoutine);
			if ((bool)_sound)
			{
				SoundManager.StopSound(_sound, GetInstanceID(), _fadeTime);
			}
		}
		_movingRoutine = StartCoroutine(MoveToPosition(destination, moveSpeed, fadeTime));
	}

	private IEnumerator MoveToPosition(Vector3 destination, float moveSpeed, float fadeTime)
	{
		_fadeTime = fadeTime;
		if ((bool)_sound)
		{
			SoundManager.PlaySound(_sound, GetInstanceID(), base.transform);
		}
		Vector3 startPosition = base.transform.position;
		float moveTime = Vector3.Distance(startPosition, destination) / moveSpeed;
		float moveTimer = 0f;
		while (moveTimer <= moveTime)
		{
			base.transform.position = Vector3.Lerp(startPosition, destination, moveTimer / moveTime);
			moveTimer += Time.deltaTime;
			yield return null;
		}
		base.transform.position = destination;
		if ((bool)_sound)
		{
			SoundManager.StopSound(_sound, GetInstanceID(), fadeTime);
		}
		_movingRoutine = null;
	}
}
