using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class PackedAssetBundleLoader
{
	public Dictionary<string, PackedAssetBundleInfo> manifestData;

	public void Init(PackedAssetBundleManifest assetBundleManifest)
	{
		manifestData = assetBundleManifest.bundleInfos.ToDictionary((PackedAssetBundleInfo info) => info.bundleName);
	}
}
