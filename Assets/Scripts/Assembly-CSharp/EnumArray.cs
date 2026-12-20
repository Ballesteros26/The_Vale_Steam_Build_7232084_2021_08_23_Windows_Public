using System;
using UnityEngine;

public class EnumArray : PropertyAttribute
{
	public Type propType;

	public EnumArray(Type aType)
	{
		propType = aType;
	}
}
