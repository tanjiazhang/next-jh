using System.Collections.Generic;
using UnityEngine;

public class DialogInfos : ScriptableObject
{
	[SerializeField]
	public int headid;

	[SerializeField]
	public List<DialogInfo> dialogs = new List<DialogInfo>();
}
