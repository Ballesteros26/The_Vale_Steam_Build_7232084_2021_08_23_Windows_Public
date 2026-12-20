using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MessageBox : MonoBehaviour
{
	public class Message
	{
		public bool Active;

		public MessageInfo Info;

		public Action LeftButtonCallback;

		public Action RightButtonCallback;
	}

	[SerializeField]
	private GameObject _raycastBlocker;

	[Header("Box Text")]
	[SerializeField]
	private TMP_Text _messageText;

	[SerializeField]
	private TMP_Text _leftButtonText;

	[SerializeField]
	private TMP_Text _rightButtonText;

	[Header("Animation")]
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private string _closeTrigger = "Close";

	[SerializeField]
	private string _openTrigger = "Open";

	private List<Message> _messageList = new List<Message>();

	private Message _currentMessage;

	private GameObject _menuSelectCache;

	public void QueueMessageBox(MessageInfo msg, Action rightButtonCallback = null, Action leftButtonCallback = null)
	{
		Message message = new Message();
		message.Info = msg;
		message.LeftButtonCallback = leftButtonCallback;
		message.RightButtonCallback = rightButtonCallback;
		_messageList.Add(message);
	}

	public bool IsMessageBoxOpen()
	{
		if (_currentMessage == null)
		{
			return _messageList.Count > 0;
		}
		return true;
	}

	public void LeftButtonSelected()
	{
		if (_currentMessage != null && _currentMessage.Info.LeftButtonText != string.Empty)
		{
			_currentMessage.LeftButtonCallback?.Invoke();
			CloseMessageBox();
		}
	}

	public void RightButtonSelected()
	{
		if (_currentMessage != null && _currentMessage.Info.RightButtonText != string.Empty)
		{
			_currentMessage.RightButtonCallback?.Invoke();
			CloseMessageBox();
		}
	}

	private void Update()
	{
		if (_currentMessage != null)
		{
			if (_messageList.Count > 1)
			{
				Message highestPriorityMessage = GetHighestPriorityMessage();
				if (highestPriorityMessage != _currentMessage)
				{
					_currentMessage = null;
					_animator.SetTrigger(_closeTrigger);
					ShowMessageBox(highestPriorityMessage);
				}
			}
			{
				foreach (InputDevice device in InputSystem.devices)
				{
					if (device is Gamepad gamepad)
					{
						if (gamepad.buttonSouth.wasPressedThisFrame)
						{
							RightButtonSelected();
						}
						else if (gamepad.buttonEast.wasPressedThisFrame)
						{
							LeftButtonSelected();
						}
					}
				}
				return;
			}
		}
		if (_messageList.Count > 0)
		{
			_menuSelectCache = GameManager.MenuSelection;
			GameManager.MenuSelection = null;
			InputManager.SetInputPriority(InputPriority.MessageBox);
			_raycastBlocker.SetActive(value: true);
			Hud.MessageBoxOpened?.Invoke();
			ShowMessageBox(GetHighestPriorityMessage());
		}
	}

	private Message GetHighestPriorityMessage()
	{
		Message message = _messageList[0];
		for (int i = 1; i < _messageList.Count; i++)
		{
			if (message.Info.Priority < _messageList[i].Info.Priority)
			{
				message = _messageList[i];
			}
		}
		return message;
	}

	private void ShowMessageBox(Message msg)
	{
		if (_currentMessage != null)
		{
			Debug.LogWarning("We are trying to show a message while there is already one!");
		}
		_currentMessage = msg;
		_messageText.text = msg.Info.MessageText;
		_leftButtonText.text = msg.Info.LeftButtonText;
		_rightButtonText.text = msg.Info.RightButtonText;
		_animator.SetTrigger(_openTrigger);
		SoundManager.PauseAllSounds(pause: true);
		SoundManager.PlaySound(msg.Info.MessageAudio, GetInstanceID(), PlayerManager.Player.SoundSource(Player.eSoundSources.FrontCenter));
	}

	private void CloseMessageBox()
	{
		SoundManager.StopSound(_currentMessage.Info.MessageAudio, GetInstanceID());
		SoundManager.PauseAllSounds(pause: false);
		_messageList.Remove(_currentMessage);
		_currentMessage = null;
		_animator.SetTrigger(_closeTrigger);
		if (_messageList.Count > 0)
		{
			Message highestPriorityMessage = GetHighestPriorityMessage();
			ShowMessageBox(highestPriorityMessage);
			return;
		}
		InputManager.UnsetInputPriority(InputPriority.MessageBox);
		_raycastBlocker.SetActive(value: false);
		Hud.MessageBoxClosed?.Invoke();
		GameManager.MenuSelection = _menuSelectCache;
	}
}
