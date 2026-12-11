using System.Collections.Generic;
using SweetPotato;

public static class TargetManager
{
	public static readonly float TabSearchRange = 15f;

	public static List<long> GetTargetsGuidNearbyTargetRole(UnitController targetRole, float range)
	{
		List<long> list = new List<long>();
		if (targetRole == null)
		{
			return list;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && !targetRole.IsInRange(unitController, range))
			{
				list.Add(unitController.m_Entity.guid);
			}
		}
		return list;
	}

	public static List<long> GetAttackableTargetsGuidNearbyTargetRole(UnitController attacker, UnitController targetRole, float range)
	{
		List<long> targetsGuidNearbyTargetRole = GetTargetsGuidNearbyTargetRole(targetRole, range);
		for (int num = targetsGuidNearbyTargetRole.Count; num >= 0; num--)
		{
			if (!attacker.CanAttack(WorldManager.Instance.GetUnit(targetsGuidNearbyTargetRole[num])))
			{
				targetsGuidNearbyTargetRole.RemoveAt(num);
			}
		}
		return targetsGuidNearbyTargetRole;
	}

	public static UnitController FindNearestTargetWithinRange(UnitController attacker, float range, bool attackable = true)
	{
		float num = range;
		UnitController result = null;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (!(unitController == null) && !unitController.m_Entity.IsDead() && (!attackable || attacker.CanAttack(unitController)))
			{
				float magnitude = (attacker.transform.position - unitController.transform.position).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					result = unitController;
				}
			}
		}
		return result;
	}
}
