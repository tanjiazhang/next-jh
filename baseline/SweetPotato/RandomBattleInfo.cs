using UnityEngine;

namespace SweetPotato;

public class RandomBattleInfo
{
	public int battleId;

	public Vector3 mapPos = Vector3.zero;

	public Vector3 mapEularAngle = Vector3.zero;

	public bool mbIncludeTeam;

	public RandomBattleInfo(int _mapType, Vector3 _mapPos, Vector3 _mapEularAngle, bool _mbIncludeTeam = true)
	{
		battleId = _mapType;
		mapPos = _mapPos;
		mapEularAngle = _mapEularAngle;
		mbIncludeTeam = _mbIncludeTeam;
	}
}
