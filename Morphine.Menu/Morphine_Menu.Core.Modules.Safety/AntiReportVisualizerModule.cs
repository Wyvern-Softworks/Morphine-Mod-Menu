using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Report Visualizer", "Safety", "Shows report button range.", false, 4, ModType.Toggle, false)]
internal class AntiReportVisualizerModule : MonoBehaviour
{
	private void OnEnable()
	{
		AntiReportModule.bool_0 = true;
	}

	private void OnDisable()
	{
		AntiReportModule.bool_0 = false;
	}

	private void OnDestroy()
	{
		AntiReportModule.bool_0 = false;
	}
}
