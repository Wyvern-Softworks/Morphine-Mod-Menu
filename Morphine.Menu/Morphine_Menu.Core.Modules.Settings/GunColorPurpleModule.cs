using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Gun Color: Purple", "Settings", "Cycle gun colors", false, 4, ModType.Action, false)]
internal class GunColorPurpleModule : MonoBehaviour
{
	private readonly struct ColorOption(string name, Color idle, Color shooting)
	{
		public readonly string Name = name;

		public readonly Color IdleColor = idle;

		public readonly Color ShootingColor = shooting;
	}

	private static int currentIndex;

	private static readonly ColorOption[] colorOptions = new ColorOption[10]
	{
		new ColorOption("Purple", new Color(0.35f, 0.01f, 0.41f), new Color(0.7f, 0.01f, 0.82f)),
		new ColorOption("Red", new Color(0.4f, 0.05f, 0.05f), new Color(0.9f, 0.1f, 0.1f)),
		new ColorOption("Blue", new Color(0.05f, 0.1f, 0.4f), new Color(0.1f, 0.3f, 0.9f)),
		new ColorOption("Green", new Color(0.05f, 0.3f, 0.05f), new Color(0.1f, 0.8f, 0.1f)),
		new ColorOption("Orange", new Color(0.4f, 0.2f, 0f), new Color(0.9f, 0.5f, 0f)),
		new ColorOption("Cyan", new Color(0f, 0.3f, 0.35f), new Color(0f, 0.8f, 0.9f)),
		new ColorOption("Pink", new Color(0.4f, 0.1f, 0.25f), new Color(0.9f, 0.3f, 0.6f)),
		new ColorOption("Yellow", new Color(0.4f, 0.4f, 0.05f), new Color(0.9f, 0.9f, 0.1f)),
		new ColorOption("White", new Color(0.4f, 0.4f, 0.4f), new Color(1f, 1f, 1f)),
		new ColorOption("Rainbow", Color.white, Color.white)
	};

	public static int CurrentIndex
	{
		get => currentIndex;
		set => currentIndex = Mathf.Clamp(value, 0, colorOptions.Length - 1);
	}

	private void OnEnable()
	{
		currentIndex = (currentIndex + 1) % colorOptions.Length;
		ApplyCurrentColor();
	}

	public static void ApplyCurrentColor()
	{
		ColorOption option = colorOptions[currentIndex];
		if (option.Name == "Rainbow")
		{
			GunUtilities.bool_5 = true;
		}
		else
		{
			GunUtilities.bool_5 = false;
			GunUtilities.color_0 = option.IdleColor;
			GunUtilities.color_1 = option.ShootingColor;
		}
		BundleManager.SetGunColorLabel("Gun Color: " + option.Name);
	}
}
