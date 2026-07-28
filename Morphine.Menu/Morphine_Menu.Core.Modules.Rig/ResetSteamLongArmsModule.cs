using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Reset Steam Long Arms", "Rig", "", false, 9, ModType.Action, false)]
internal class ResetSteamLongArmsModule : MonoBehaviour
{
	private void OnEnable()
	{
		SteamLongArmsModule.RestoreOriginalScale();
		Object.Destroy(this);
	}
}
