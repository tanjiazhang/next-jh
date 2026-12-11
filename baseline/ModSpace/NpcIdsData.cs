using System.Collections.Generic;

namespace ModSpace;

public class NpcIdsData
{
	[MyCustom(LocalStringType.modreflect_npcids_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<NpcIdData> npcIds = new List<NpcIdData>();
}
