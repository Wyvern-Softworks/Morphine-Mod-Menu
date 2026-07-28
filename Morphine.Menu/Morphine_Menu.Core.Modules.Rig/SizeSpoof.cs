using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Size Spoof", "Rig", "Appear larger to others.", false, 13, ModType.Toggle, false)]
internal class SizeSpoof : MonoBehaviour
{
	private void Update()
	{
		((Component)GorillaTagger.Instance.offlineVRRig).transform.localScale = Vector3.one * 1.5f;
		GorillaTagger.Instance.offlineVRRig.NativeScale = 1.5f;
		GTPlayer.Instance.nativeScale = 1.5f;
	}

	private void OnDisable()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		Object obj;
		if ((object)instance != null)
		{
			obj = instance.offlineVRRig;
			if (obj != null)
			{
				goto IL_0040;
			}
		}
		else
		{
			obj = null;
			if (obj != null)
			{
				goto IL_0040;
			}
		}
		goto IL_0072;
		IL_0072:
		obj = GTPlayer.Instance;
		if (obj != null)
		{
			GTPlayer.Instance.nativeScale = 1f;
		}
		return;
		IL_0040:
		((Component)GorillaTagger.Instance.offlineVRRig).transform.localScale = Vector3.one;
		GorillaTagger.Instance.offlineVRRig.NativeScale = 1f;
		goto IL_0072;
	}

	private void OnDestroy()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		Object obj;
		if ((object)instance != null)
		{
			obj = instance.offlineVRRig;
			if (obj != null)
			{
				goto IL_0040;
			}
		}
		else
		{
			obj = null;
			if (obj != null)
			{
				goto IL_0040;
			}
		}
		goto IL_0072;
		IL_0072:
		obj = GTPlayer.Instance;
		if (obj != null)
		{
			GTPlayer.Instance.nativeScale = 1f;
		}
		return;
		IL_0040:
		((Component)GorillaTagger.Instance.offlineVRRig).transform.localScale = Vector3.one;
		GorillaTagger.Instance.offlineVRRig.NativeScale = 1f;
		goto IL_0072;
	}
}
