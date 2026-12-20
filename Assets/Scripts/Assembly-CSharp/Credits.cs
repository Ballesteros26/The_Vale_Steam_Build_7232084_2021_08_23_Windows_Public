using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Credits : MonoBehaviour
{
	[Tooltip("Number between 'd' and 'edit' Example: 1-LZzKVsBlDp9RaeXjzGNA8yfDWyRxuUX3SQNuBUbDoI")]
	[SerializeField]
	private string _googleFileGuid;

	[Tooltip("Number after 'gid=' Example: 0")]
	[SerializeField]
	private string _googleSheetGuid;

	[SerializeField]
	private string _outputFilePath;

	[SerializeField]
	private TMP_FontAsset _fontType;

	[SerializeField]
	private Color _fontColor = Color.white;

	[SerializeField]
	private float _fontSizeName = 1f;

	[SerializeField]
	private float _fontSizeRole = 1f;

	[SerializeField]
	private float _fontSizeSection = 1f;

	[SerializeField]
	private float _fontSizeSpace = 1f;

	[SerializeField]
	private SoundEvent _music;

	[SerializeField]
	private float _musicLength = 10f;

	[SerializeField]
	private float _musicFadeOutTime = 1f;

	[SerializeField]
	private GameObject[] _platformCredits = new GameObject[Enum.GetNames(typeof(ePlatform)).Length];

	[SerializeField]
	private float[] _platformCreditLengths = new float[Enum.GetNames(typeof(ePlatform)).Length];

	[SerializeField]
	private bool _allowSkip;

	private void Start()
	{
		StartCoroutine(ProcessCredits());
	}

	private IEnumerator ProcessCredits()
	{
		SoundManager.PlaySound(_music, GetInstanceID(), base.transform);
		float currentTime = 0f;
		Vector3 vector = CameraManager.Camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, base.transform.position.z));
		Vector3 vector2 = CameraManager.Camera.ViewportToWorldPoint(new Vector3(0.5f, 0f, base.transform.position.z));
		float num = vector.y - vector2.y;
		float scrollSpeed = (_platformCreditLengths[(int)PlatformManager.ActivePlatform] + num) / _musicLength;
		GameObject platformCredit = _platformCredits[(int)PlatformManager.ActivePlatform];
		platformCredit.SetActive(value: true);
		while (currentTime < _musicLength)
		{
			if (_allowSkip)
			{
				if (Time.deltaTime == 0f)
				{
					Hud.HideSkip();
				}
				else
				{
					if (InputManager.PriorityActive(InputPriority.Game) && InputManager.MenuShowSkip.triggered)
					{
						Hud.ShowSkip();
					}
					if (InputManager.PriorityActive(InputPriority.Game) && InputManager.MenuSkip.triggered)
					{
						break;
					}
				}
			}
			if (InputManager.PriorityActive(InputPriority.Game) && InputManager.MenuCancel.triggered)
			{
				break;
			}
			platformCredit.transform.Translate(0f, scrollSpeed * Time.deltaTime, 0f);
			currentTime += Time.deltaTime;
			yield return null;
		}
		Hud.FadeToBlack();
		SoundManager.StopSound(_music, GetInstanceID(), _musicFadeOutTime);
		yield return new WaitForSeconds(_musicFadeOutTime);
		GameManager.LoadMainMenu();
	}
}
