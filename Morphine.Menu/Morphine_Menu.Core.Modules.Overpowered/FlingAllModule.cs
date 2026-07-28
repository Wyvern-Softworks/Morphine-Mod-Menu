using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Fling All", "Overpowered", "Launches all gripping players. [TARGET MUST GRIP]", false, 33, ModType.Toggle, false)]
internal class FlingAllModule : MonoBehaviour
{
	private static string string_0;

	private static readonly Vector3 vector3_0;

	private bool bool_0;

	private VRRig vrrig_0;

	private NetPlayer netPlayer_0;

	private bool bool_1;

	private Vector3 vector3_1;

	private int int_0;

	private int int_1;

	private void Update()
	{
		GameUtilities.TentacleHelper.AdvanceFlingFrame();
		FlingAllModule flingAllModule;
		if (!PhotonNetwork.InRoom)
		{
			flingAllModule = this;
			flingAllModule.method_0();
			return;
		}
		flingAllModule = this;
		FlingAllModule flingAllModule2;
		if (!flingAllModule.bool_0)
		{
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			bool flag = true;
			flingAllModule2 = this;
			flingAllModule2.bool_0 = flag;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		flingAllModule = this;
		int num;
		if (flingAllModule.int_1 > 0)
		{
			GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
			Component component = offlineVRRig;
			GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, component.transform.position);
			flingAllModule = this;
			num = flingAllModule.int_1 - 1;
			flingAllModule2 = this;
			flingAllModule2.int_1 = num;
			return;
		}
		flingAllModule = this;
		if (flingAllModule.int_0 > 0)
		{
			flingAllModule = this;
			if (flingAllModule.vrrig_0 != null)
			{
				flingAllModule = this;
				if (flingAllModule.netPlayer_0 != null)
				{
					flingAllModule = this;
					if (flingAllModule.netPlayer_0.InRoom)
					{
						flingAllModule = this;
						NetPlayer netPlayer = flingAllModule.netPlayer_0;
						flingAllModule = this;
						VRRig vrrig_ = flingAllModule.vrrig_0;
						flingAllModule = this;
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer, vrrig_, flingAllModule.bool_1);
						flingAllModule = this;
						Vector3 vector = flingAllModule.vector3_1 + vector3_0 * 1774f;
						flingAllModule = this;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector, flingAllModule.int_0 <= 1);
						flingAllModule = this;
						num = flingAllModule.int_0 - 1;
						flingAllModule2 = this;
						flingAllModule2.int_0 = num;
						flingAllModule = this;
						if (flingAllModule.int_0 <= 0)
						{
							GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
							flingAllModule = this;
							GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, flingAllModule.vector3_1 + vector3_0 * 1774f, bool_1: true);
							VRRig vRRig = null;
							flingAllModule2 = this;
							flingAllModule2.vrrig_0 = vRRig;
							NetPlayer netPlayer2 = null;
							flingAllModule2 = this;
							flingAllModule2.netPlayer_0 = netPlayer2;
							num = 3;
							flingAllModule2 = this;
							flingAllModule2.int_1 = num;
						}
						return;
					}
				}
			}
		}
		num = 0;
		flingAllModule2 = this;
		flingAllModule2.int_0 = num;
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				if (!current.isLocal && current.Creator != null)
				{
					VRRig vRRig = current;
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vRRig, out var _, out var _))
					{
						vRRig = current;
						flingAllModule2 = this;
						flingAllModule2.vrrig_0 = vRRig;
						NetPlayer netPlayer2 = current.Creator;
						flingAllModule2 = this;
						flingAllModule2.netPlayer_0 = netPlayer2;
						bool flag = GameUtilities.TentacleHelper.IsLeftHandPreferred(current);
						flingAllModule2 = this;
						flingAllModule2.bool_1 = flag;
						Component component = current;
						Vector3 vector2 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						flingAllModule2 = this;
						flingAllModule2.vector3_1 = vector2;
						flingAllModule = this;
						NetPlayer netPlayer3 = flingAllModule.netPlayer_0;
						flingAllModule = this;
						VRRig vrrig_2 = flingAllModule.vrrig_0;
						flingAllModule = this;
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer3, vrrig_2, flingAllModule.bool_1);
						flingAllModule = this;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, flingAllModule.vector3_1, bool_1: true);
						num = 12;
						flingAllModule2 = this;
						flingAllModule2.int_0 = num;
						break;
					}
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private void method_0()
	{
		if (bool_0)
		{
			try
			{
				VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
				GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
				GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, ((Component)offlineVRRig).transform.position, bool_1: true);
			}
			catch
			{
			}
			GameUtilities.TentacleHelper.EndHighFrequencySerialization();
		}
		FlingAllModule flingAllModule = this;
		flingAllModule.bool_0 = false;
		flingAllModule = this;
		flingAllModule.int_0 = 0;
		flingAllModule = this;
		flingAllModule.int_1 = 0;
		flingAllModule = this;
		flingAllModule.vrrig_0 = null;
		flingAllModule = this;
		flingAllModule.netPlayer_0 = null;
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}

	static FlingAllModule()
	{
		char[] array;
		char[] value = (array = new char[8]);
		array[0] = 'F';
		array[1] = 'l';
		array[2] = 'i';
		array[3] = 'n';
		array[4] = 'g';
		array[5] = 'A';
		array[6] = 'l';
		array[7] = 'l';
		string_0 = new string(value);
		vector3_0 = new Vector3(-1f, -1f, -1f).normalized;
	}
}
