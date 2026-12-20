using System;
using System.IO;
using UnityEngine;

[Serializable]
public abstract class SaveData : ScriptableObject
{
	protected float SaveVersion;

	protected int _saveDataMaxSize;

	public byte[] WriteToBuffer()
	{
		MemoryStream memoryStream = new MemoryStream(_saveDataMaxSize);
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(SaveVersion);
		InternalWriteToBuffer(binaryWriter);
		binaryWriter.Close();
		return memoryStream.GetBuffer();
	}

	public void ReadFromBuffer(byte[] buffer)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(buffer));
		SaveVersion = binaryReader.ReadSingle();
		InternalReadFromBuffer(binaryReader);
		binaryReader.Close();
	}

	protected abstract void InternalWriteToBuffer(BinaryWriter writer);

	protected abstract void InternalReadFromBuffer(BinaryReader reader);

	public abstract void ConvertSaveToGame();

	public abstract void ConvertGameToSave(bool fullSave);
}
