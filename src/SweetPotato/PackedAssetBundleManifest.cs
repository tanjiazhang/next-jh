using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

[Serializable]
public class PackedAssetBundleManifest : ScriptableObject
{
	[SerializeField]
	public List<PackedAssetBundleInfo> bundleInfos = new List<PackedAssetBundleInfo>();
}
