using System.Collections.Generic;
using System.IO;

namespace SweetPotato;

public class PlayerBattleManager
{
	private Dictionary<int, BattleResult> ChacheBattle = new Dictionary<int, BattleResult>();

	public void Load(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int battleId = reader.ReadInt32();
			BattleResult battleResult = (BattleResult)reader.ReadInt32();
			AddToBattleLog(battleId, battleResult);
		}
	}

	public void Save(BinaryWriter writer)
	{
		writer.Write(ChacheBattle.Count);
		foreach (KeyValuePair<int, BattleResult> item in ChacheBattle)
		{
			writer.Write(item.Key);
			writer.Write((int)item.Value);
		}
	}

	public void AddToBattleLog(int _battleId, BattleResult _battleResult)
	{
		if (!ChacheBattle.ContainsKey(_battleId))
		{
			ChacheBattle.Add(_battleId, _battleResult);
		}
		else
		{
			ChacheBattle[_battleId] = _battleResult;
		}
	}
}
