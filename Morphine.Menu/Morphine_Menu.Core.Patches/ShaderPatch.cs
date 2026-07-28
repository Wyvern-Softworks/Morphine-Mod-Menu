using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[HarmonyPatch(typeof(GameObject), "CreatePrimitive")]
public class ShaderPatch
{
	private static readonly char[] _sn;

	private static Shader _cached;

	private static Shader GetShader()
	{
		if (_cached == null)
		{
			_cached = Shader.Find(new string(_sn));
		}
		return _cached;
	}

	private static void Postfix(GameObject __result)
	{
		Shader shader = GetShader();
		if (shader != null)
		{
			__result.GetComponent<Renderer>().material.shader = shader;
			__result.GetComponent<Renderer>().material.color = Color.black;
		}
	}

	static ShaderPatch()
	{
		char[] array = new char[21];
		Buffer.BlockCopy(dst: array, src: new byte[42]
		{
			71, 0, 111, 0, 114, 0, 105, 0, 108, 0,
			108, 0, 97, 0, 84, 0, 97, 0, 103, 0,
			47, 0, 85, 0, 98, 0, 101, 0, 114, 0,
			83, 0, 104, 0, 97, 0, 100, 0, 101, 0,
			114, 0
		}, srcOffset: 0, dstOffset: 0, count: 42);
		_sn = array;
	}
}
