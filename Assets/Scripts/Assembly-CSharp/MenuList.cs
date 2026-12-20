using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuList : MonoBehaviour
{
	[SerializeField]
	private GameObject _firstSelectObject;

	private Button _firstSelectButton;

	private GameObject _lastSelection;

	[SerializeField]
	private GameObject _lastMenu;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private InputPriority _inputPriority = InputPriority.UI;

	[Header("Sound Events")]
	[SerializeField]
	private SoundEvent _menuNameSound;

	[SerializeField]
	private SoundEvent _confirmSound;

	[SerializeField]
	private SoundEvent _cycleSound;

	[SerializeField]
	private SoundEvent _clickSound;

	private Coroutine _introPrompt;

	public void DisableMenu()
	{
		_canvasGroup.interactable = false;
	}

	public void SwitchToLastMenu()
	{
		base.gameObject.SetActive(value: false);
		_lastMenu.SetActive(value: true);
	}

	private void OnEnable()
	{
		_canvasGroup.interactable = true;
		_lastSelection = null;
		_firstSelectButton = _firstSelectObject.GetComponent<Button>();
		_introPrompt = StartCoroutine(PlayIntroPrompt());
	}

	private void OnDisable()
	{
		StopAudioPrompt();
		GameManager.MenuSelection = null;
		_firstSelectButton.interactable = true;
	}

	private void Update()
	{
		GameObject menuSelection = GameManager.MenuSelection;
		if (!_canvasGroup.interactable || !InputManager.PriorityActive(_inputPriority))
		{
			return;
		}
		if ((bool)menuSelection)
		{
			if (!InputManager.PriorityActive(InputPriority.MessageBox) && InputManager.MenuConfirm.triggered)
			{
				MenuListItem component = menuSelection.GetComponent<MenuListItem>();
				if ((bool)component && component.CanSubmit())
				{
					StopAudioPrompt();
					component.Deselected();
					SoundManager.PlaySound(_clickSound, GetInstanceID(), PlayerManager.Player.Head);
					component.Submit();
				}
				MenuSubMenu component2 = base.gameObject.GetComponent<MenuSubMenu>();
				if ((bool)component2)
				{
					component2.Confirm();
				}
			}
			else if (!InputManager.PriorityActive(InputPriority.MessageBox) && InputManager.MenuCancel.triggered)
			{
				if ((bool)_lastMenu)
				{
					SwitchToLastMenu();
				}
				MenuSubMenu component3 = base.gameObject.GetComponent<MenuSubMenu>();
				if ((bool)component3)
				{
					component3.Cancel();
				}
			}
			else if ((bool)_lastSelection && menuSelection != _lastSelection)
			{
				if (_lastSelection == _firstSelectObject)
				{
					_firstSelectButton.interactable = false;
				}
				MenuListItem component4 = _lastSelection.GetComponent<MenuListItem>();
				if ((bool)component4)
				{
					component4.Deselected();
				}
				StopAudioPrompt();
				MenuListItem component5 = menuSelection.GetComponent<MenuListItem>();
				if ((bool)component5)
				{
					component5.SubmitAudio = _confirmSound;
					component5.Selected();
				}
			}
			_lastSelection = menuSelection;
		}
		else if (!Hud.IsMessageBoxOpen())
		{
			_firstSelectButton.interactable = true;
			GameManager.MenuSelection = _firstSelectObject;
		}
	}

	private void StopAudioPrompt()
	{
		if (_introPrompt != null)
		{
			StopCoroutine(_introPrompt);
		}
		_introPrompt = null;
		SoundManager.StopSound(_menuNameSound, GetInstanceID());
		SoundManager.StopSound(_cycleSound, GetInstanceID());
	}

	private IEnumerator PlayIntroPrompt()
	{
		if ((bool)_menuNameSound)
		{
			SoundManager.PlaySound(_menuNameSound, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
			while (SoundManager.IsSoundPlaying(_menuNameSound, GetInstanceID()))
			{
				yield return null;
			}
		}
		if ((bool)_cycleSound)
		{
			SoundManager.PlaySound(_cycleSound, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
		}
	}
}
