using UnityEngine;

public class MenuItemAudioChainList : MenuItemAudioChain
{
	[SerializeField]
	private SoundEvent[] _audioChain;

	protected override SoundEvent[] GetAudioChain()
	{
		return _audioChain;
	}
}
