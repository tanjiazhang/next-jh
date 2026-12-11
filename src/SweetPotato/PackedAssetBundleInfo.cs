using System;
using UnityEngine;

namespace SweetPotato;

[Serializable]
public class PackedAssetBundleInfo
{
	[SerializeField]
	public string bundleName;

	[SerializeField]
	public ulong offset;

	[SerializeField]
	public ulong size;
}
