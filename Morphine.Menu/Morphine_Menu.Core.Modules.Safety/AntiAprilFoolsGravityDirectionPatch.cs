using System;
using GorillaTag.Gravity;
using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(MonkeGravityController), "SetPersonalGravityDirection", new Type[] { typeof(Vector3) })]
internal class AntiAprilFoolsGravityDirectionPatch
{
	private static bool Prefix(ref Vector3 direction)
	{
		if (AntiAprilFools.bool_0)
		{
			direction = Vector3.up;
		}
		return true;
	}
}
