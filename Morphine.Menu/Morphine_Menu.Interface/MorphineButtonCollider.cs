using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Morphine_Menu.Interface;

internal class MorphineButtonCollider : MonoBehaviour
{
	public bool bool_0;

	public string string_0;

	public int int_0 = -1;

	public ModType modType_0;

	public bool bool_1;

	public string string_1 = "";

	public bool bool_2;

	public bool bool_3;

	public string string_2 = "";

	private void OnTriggerEnter(Collider other)
	{
		Object obj = null;
		Object obj2 = other;
		if (obj2 == obj)
		{
			return;
		}
		GameObject gameObject_ = Main.gameObject_0;
		obj = null;
		obj2 = gameObject_;
		if (obj2 == obj)
		{
			return;
		}
		Component component = other;
		GameObject obj3 = component.gameObject;
		obj = gameObject_;
		obj2 = obj3;
		if (obj2 != obj)
		{
			return;
		}
		if (string_1 == "Leave")
		{
			method_0();
			method_1();
			component = this;
			Button component2 = component.GetComponent<Button>();
			obj = null;
			obj2 = component2;
			if (obj2 != obj)
			{
				((UnityEvent)component2.onClick).Invoke();
			}
		}
		else if (BundleManager.TryConsumeButtonClick())
		{
			method_0();
			method_1();
			method_2();
		}
	}

	private void method_0()
	{
		try
		{
			GorillaTagger.Instance.StartVibration(!MenuHandRightModule.bool_0, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
		}
		catch
		{
		}
	}

	private void method_1()
	{
		try
		{
			if (MenuHandRightModule.bool_0)
			{
				GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(106, isLeftHand: false, 0.4f);
			}
			else
			{
				GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(106, isLeftHand: true, 0.4f);
			}
		}
		catch
		{
		}
	}

	private void method_2()
	{
		string text2;
		string text3;
		if (bool_1)
		{
			string text = string_1;
			text2 = "Forward";
			text3 = text;
			if (!(text3 == text2))
			{
				text2 = "Previous";
				text3 = text;
				if (!(text3 == text2))
				{
					text2 = "Home";
					text3 = text;
					if (!(text3 == text2))
					{
						text2 = "KickMaster";
						text3 = text;
						if (text3 == text2)
						{
							Component component = this;
							Button component2 = component.GetComponent<Button>();
							Object obj = component2;
							if (obj != null)
							{
								((UnityEvent)component2.onClick).Invoke();
							}
						}
					}
					else
					{
						BundleManager.ReturnToRootMenu();
					}
				}
				else
				{
					BundleManager.ChangePage(-1);
				}
			}
			else
			{
				BundleManager.ChangePage(1);
			}
			return;
		}
		if (bool_0 && !string.IsNullOrEmpty(string_0))
		{
			BundleManager.NavigateToCategory(string_0);
			return;
		}
		string text4 = string_1;
		text2 = "SoundboardHearSelf";
		text3 = text4;
		if (text3 == text2)
		{
			SoundboardManager.HearSelf = !SoundboardManager.bool_0;
			text3 = (SoundboardManager.bool_0 ? "Hear Self: On" : "Hear Self: Off");
			BundleManager.SetSoundboardHearSelfLabel(text3);
			Component component = this;
			Button component3 = component.GetComponent<Button>();
			Object obj = component3;
			if (obj != null)
			{
				BundleManager.SetButtonState(component3, SoundboardManager.bool_0);
			}
			ModConfiguration.SaveIfEnabled();
		}
		else if (bool_3 && !string.IsNullOrEmpty(string_2))
		{
			if (SoundboardManager.IsPlaying(string_2))
			{
				SoundboardManager.Stop();
			}
			else
			{
				SoundboardManager.Play(string_2);
			}
			BundleManager.RefreshMenu();
		}
		else if (int_0 >= 0)
		{
			Component component = this;
			Button component4 = component.GetComponent<Button>();
			Object obj = component4;
			if (obj != null)
			{
				BundleManager.ToggleModAtIndex(int_0, component4, bool_2);
			}
		}
	}
}
