using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Gun Tracer: Straight", "Settings", "Cycle tracer styles", false, 3, ModType.Action, false)]
internal class GunTracerStraightModule : MonoBehaviour
{
	private readonly struct TracerOption(string name, GunUtilities.TracerStyle style)
	{
		public readonly string Name = name;

		public readonly GunUtilities.TracerStyle Style = style;
	}

	private static int currentIndex;

	private static readonly TracerOption[] tracerOptions;

	public static int CurrentIndex
	{
		get => currentIndex;
		set => currentIndex = Mathf.Clamp(value, 0, tracerOptions.Length - 1);
	}

	private void OnEnable()
	{
		currentIndex = (currentIndex + 1) % tracerOptions.Length;
		ApplyCurrentTracer();
	}

	public static void ApplyCurrentTracer()
	{
		TracerOption option = tracerOptions[currentIndex];
		GunUtilities.CurrentTracer = option.Style;
		BundleManager.SetGunTracerLabel("Gun Tracer: " + option.Name);
	}

	static GunTracerStraightModule()
	{
		TracerOption[] array = new TracerOption[6];
		GunUtilities.TracerStyle style = GunUtilities.TracerStyle.Straight;
		string text = "Straight";
		array[0] = new TracerOption(text, style);
		style = GunUtilities.TracerStyle.Wavy;
		text = "Wavy";
		array[1] = new TracerOption(text, style);
		style = GunUtilities.TracerStyle.Wiggle;
		text = "Wiggle";
		array[2] = new TracerOption(text, style);
		style = GunUtilities.TracerStyle.Tether;
		text = "Tether";
		array[3] = new TracerOption(text, style);
		style = GunUtilities.TracerStyle.Zigzag;
		text = "Zigzag";
		array[4] = new TracerOption(text, style);
		style = GunUtilities.TracerStyle.Off;
		text = "Off";
		array[5] = new TracerOption(text, style);
		tracerOptions = array;
	}
}
