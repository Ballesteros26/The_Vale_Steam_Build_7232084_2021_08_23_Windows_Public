using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public static class WwiseResonanceAudio
{
	private struct RoomProperties
	{
		public float positionX;

		public float positionY;

		public float positionZ;

		public float rotationX;

		public float rotationY;

		public float rotationZ;

		public float rotationW;

		public float dimensionsX;

		public float dimensionsY;

		public float dimensionsZ;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialLeft;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialRight;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialBottom;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialTop;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialFront;

		public WwiseResonanceAudioRoom.SurfaceMaterial materialBack;

		public float reflectionScalar;

		public float reverbGain;

		public float reverbTime;

		public float reverbBrightness;
	}

	public const float maxGainDb = 24f;

	public const float minGainDb = -24f;

	public const float maxReverbBrightness = 1f;

	public const float minReverbBrightness = -1f;

	public const float maxReverbTime = 3f;

	public const float maxReflectivity = 2f;

	public static string roomEffectsBusName = "Room Effects Bus";

	private static Transform listenerTransform = null;

	private const uint companyId = 272u;

	private const uint roomEffectsPluginId = 200u;

	private static readonly Matrix4x4 flipZ = Matrix4x4.Scale(new Vector3(1f, 1f, -1f));

	private static readonly int roomPropertiesSize = Marshal.SizeOf(typeof(RoomProperties));

	private static Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);

	private static List<WwiseResonanceAudioRoom> enabledRooms = new List<WwiseResonanceAudioRoom>();

	private static Transform ListenerTransform
	{
		get
		{
			if (listenerTransform == null)
			{
				AkAudioListener akAudioListener = null;
				if (Manager<CameraManager>.Exists)
				{
					akAudioListener = CameraManager.Camera.gameObject.GetComponent<AkAudioListener>();
				}
				if (akAudioListener != null && akAudioListener.isDefaultListener)
				{
					listenerTransform = akAudioListener.transform;
				}
				else
				{
					Debug.LogError("Cannot find the default AkAudioListener in the scene.");
				}
			}
			return listenerTransform;
		}
	}

	public static void UpdateAudioRoom(WwiseResonanceAudioRoom room, bool roomEnabled)
	{
		if (roomEnabled)
		{
			if (!enabledRooms.Contains(room))
			{
				enabledRooms.Add(room);
			}
		}
		else
		{
			enabledRooms.Remove(room);
		}
		uint iDFromString = AkSoundEngine.GetIDFromString(roomEffectsBusName);
		if (enabledRooms.Count > 0)
		{
			RoomProperties roomProperties = GetRoomProperties(enabledRooms[enabledRooms.Count - 1]);
			IntPtr intPtr = Marshal.AllocHGlobal(roomPropertiesSize);
			Marshal.StructureToPtr(roomProperties, intPtr, fDeleteOld: false);
			AkSoundEngine.SendPluginCustomGameData(iDFromString, null, AkPluginType.AkPluginTypeMixer, 272u, 200u, intPtr, (uint)roomPropertiesSize);
			Marshal.FreeHGlobal(intPtr);
		}
		else
		{
			AkSoundEngine.SendPluginCustomGameData(iDFromString, null, AkPluginType.AkPluginTypeMixer, 272u, 200u, IntPtr.Zero, 0u);
		}
	}

	public static bool IsListenerInsideRoom(WwiseResonanceAudioRoom room)
	{
		if (ListenerTransform == null)
		{
			return false;
		}
		Vector3 vector = ListenerTransform.position - room.transform.position;
		Quaternion quaternion = Quaternion.Inverse(room.transform.rotation);
		bounds.size = Vector3.Scale(room.transform.lossyScale, room.size);
		return bounds.Contains(quaternion * vector);
	}

	private static float ConvertAmplitudeFromDb(float db)
	{
		return Mathf.Pow(10f, 0.05f * db);
	}

	private static void ConvertAudioTransformFromUnity(ref Vector3 position, ref Quaternion rotation)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(position, rotation, Vector3.one);
		matrix4x = flipZ * matrix4x * flipZ;
		position = matrix4x.GetColumn(3);
		rotation = Quaternion.LookRotation(matrix4x.GetColumn(2), matrix4x.GetColumn(1));
	}

	private static RoomProperties GetRoomProperties(WwiseResonanceAudioRoom room)
	{
		Vector3 position = room.transform.position;
		Quaternion rotation = room.transform.rotation;
		Vector3 vector = Vector3.Scale(room.transform.lossyScale, room.size);
		ConvertAudioTransformFromUnity(ref position, ref rotation);
		RoomProperties result = default;
		result.positionX = position.x;
		result.positionY = position.y;
		result.positionZ = position.z;
		result.rotationX = rotation.x;
		result.rotationY = rotation.y;
		result.rotationZ = rotation.z;
		result.rotationW = rotation.w;
		result.dimensionsX = vector.x;
		result.dimensionsY = vector.y;
		result.dimensionsZ = vector.z;
		result.materialLeft = room.leftWall;
		result.materialRight = room.rightWall;
		result.materialBottom = room.floor;
		result.materialTop = room.ceiling;
		result.materialFront = room.frontWall;
		result.materialBack = room.backWall;
		result.reverbGain = ConvertAmplitudeFromDb(room.reverbGainDb);
		result.reverbTime = room.reverbTime;
		result.reverbBrightness = room.reverbBrightness;
		result.reflectionScalar = room.reflectivity;
		return result;
	}
}
