using System;
using System.Collections.Generic;

namespace SweetPotato.YunBiao;

[Serializable]
public class BiaoTeamInfo
{
	public long mainNpc;

	public List<long> npcList = new List<long>();
}
