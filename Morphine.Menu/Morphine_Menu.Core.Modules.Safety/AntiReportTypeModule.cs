using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Report Type", "Safety", "", true, 3, ModType.Action, false)]
internal class AntiReportTypeModule : MonoBehaviour
{
	private void OnEnable()
	{
		AntiReportModule.int_0 = (AntiReportModule.int_0 + 1) % AntiReportModule.string_0.Length;
		BundleManager.SetAntiReportTypeLabel("Anti Report Type: " + AntiReportModule.string_0[AntiReportModule.int_0]);
		Object.Destroy(this);
	}
}
