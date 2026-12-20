using UnityEngine;

public class Manager<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static bool _isApplicationQuitting;

	private static T _instance;

	private static object _lock = new object();

	public static T Instance
	{
		get
		{
			lock (_lock)
			{
				if (_instance == null && !_isApplicationQuitting)
				{
					_instance = (T)Object.FindObjectOfType(typeof(T));
					if (Object.FindObjectsOfType(typeof(T)).Length > 1)
					{
						Debug.LogError("[Manager] Something is wrong.  There is more than one " + typeof(T));
					}
					if (_instance == null)
					{
						Debug.LogError("[Manager] Something is wrong.  Can't find " + typeof(T));
					}
				}
				return _instance;
			}
		}
	}

	public static bool Exists
	{
		get
		{
			if (_instance == null)
			{
				return false;
			}
			return true;
		}
	}

	public static bool IsQuitting => _isApplicationQuitting;

	private void OnApplicationQuit()
	{
		_isApplicationQuitting = true;
	}
}
