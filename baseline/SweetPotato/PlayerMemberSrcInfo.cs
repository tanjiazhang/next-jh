using UnityEngine;

namespace SweetPotato;

public class PlayerMemberSrcInfo
{
	public bool isActive = true;

	public float srcPosx;

	public float srcPosy;

	public float srcPosz;

	public PlayerMemberSrcInfo()
	{
	}

	public PlayerMemberSrcInfo(bool isA, Vector3 pos)
	{
		isActive = isA;
		srcPosx = pos.x;
		srcPosy = pos.y;
		srcPosz = pos.z;
	}
}
