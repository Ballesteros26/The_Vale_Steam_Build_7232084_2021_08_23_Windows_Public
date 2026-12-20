using UnityEngine;

public abstract class MenuListItem : MonoBehaviour
{
	public SoundEvent SubmitAudio { get; set; }

	public virtual void Selected()
	{
	}

	public virtual void Deselected()
	{
	}

	public virtual bool CanSubmit()
	{
		return false;
	}

	public virtual void Submit()
	{
	}

	private void OnDisable()
	{
		Deselected();
	}
}
