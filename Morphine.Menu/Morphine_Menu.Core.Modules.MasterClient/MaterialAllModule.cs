using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Masterclient;

[Mod("Material All", "Masterclient", "Cycles material states on all players.", false, 5, ModType.Toggle, false)]
internal class MaterialAllModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient || Time.time <= float_0 + 0.1f)
		{
			return;
		}
		float_0 = Time.time;
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				if (!(current == null) && !current.isOfflineVRRig)
				{
					GameUtilities.CyclePlayerGameModeState(current);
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

	private void OnDisable()
	{
		GameUtilities.ResetPlayerStateCycle();
	}
}
