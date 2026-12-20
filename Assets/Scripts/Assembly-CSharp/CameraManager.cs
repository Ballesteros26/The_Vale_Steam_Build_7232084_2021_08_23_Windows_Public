using UnityEngine;

public class CameraManager : Manager<CameraManager>
{
	[SerializeField]
	private Transform _headMove;

	[SerializeField]
	private Transform _headLook;

	[SerializeField]
	private Camera _camera;

	private Transform _playerHead;

	private float _shakeIntensity;

	private float _shakeTimer;

	private float _shakeBlendTimer;

	private float _shakeBlendTime;

	private Vector3 _shakeBlendStart = Vector3.zero;

	private Vector3 _shakeBlendEnd = Vector3.zero;

	public static Transform HeadMove => Manager<CameraManager>.Instance._headMove;

	public static Transform HeadLook => Manager<CameraManager>.Instance._headLook;

	public static Camera Camera => Manager<CameraManager>.Instance._camera;

	public static void CameraShake(float shakeIntensity, float shakeTime, float shakeBlendTime)
	{
		Manager<CameraManager>.Instance._shakeIntensity = shakeIntensity;
		Manager<CameraManager>.Instance._shakeTimer = shakeTime;
		Manager<CameraManager>.Instance._shakeBlendTimer = 0f;
		Manager<CameraManager>.Instance._shakeBlendTime = shakeBlendTime;
		Manager<CameraManager>.Instance._shakeBlendStart = Vector3.zero;
		Manager<CameraManager>.Instance._shakeBlendEnd = Vector3.zero;
	}

	private void Awake()
	{
		_playerHead = PlayerManager.Player.SoundSource(Player.eSoundSources.HeadNoLook);
	}

	private void LateUpdate()
	{
		_headMove.position = _playerHead.position;
		_headMove.rotation = _playerHead.rotation;
		if (_shakeTimer > 0f)
		{
			if (_shakeBlendTimer <= 0f)
			{
				_shakeBlendStart = _shakeBlendEnd;
				_shakeBlendEnd = Random.insideUnitSphere * _shakeIntensity;
				_shakeBlendEnd.z = 0f;
				_shakeBlendTimer = _shakeBlendTime;
			}
			float t = ((_shakeBlendTime != 0f) ? (_shakeBlendTimer / _shakeBlendTime) : 1f);
			_headMove.rotation *= Quaternion.Lerp(Quaternion.Euler(_shakeBlendEnd), Quaternion.Euler(_shakeBlendStart), t);
			_shakeTimer = Mathf.Max(_shakeTimer - Time.deltaTime, 0f);
			_shakeBlendTimer = Mathf.Max(_shakeBlendTimer - Time.deltaTime, 0f);
		}
	}
}
