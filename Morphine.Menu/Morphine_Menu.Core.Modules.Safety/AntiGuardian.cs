using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Guardian", "Safety", "Blocks guardian grab/drop/launch on you.", false, 11, ModType.Toggle, false)]
internal class AntiGuardian : MonoBehaviour
{
	public static bool bool_0;

	private void OnEnable()
	{
		bool_0 = true;
	}

	private void OnDisable()
	{
		bool_0 = false;
	}
}
