using UnityEngine;

namespace SweetPotato;

public class SpellInfo
{
	public long spellId;

	public bool mbForbid_NOS;

	public int costZhenQiRatio_NOS = 10000;

	public bool IsActive()
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return false;
		}
		if (mbForbid_NOS)
		{
			return false;
		}
		if ((int)((float)spellProtype.costZhenQi * ((float)costZhenQiRatio_NOS / 10000f)) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp))
		{
			return false;
		}
		return true;
	}

	public bool IsEnoughMp()
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return false;
		}
		return (int)((float)spellProtype.costZhenQi * ((float)costZhenQiRatio_NOS / 10000f)) <= WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
	}

	public void Cost(UnitController unitController)
	{
		if (!(unitController == null))
		{
			float num = (float)SpellPrototype.GetSpellProtype(spellId).costZhenQi * ((float)costZhenQiRatio_NOS / 10000f);
			if (unitController is PlayerController)
			{
				int attriResult = unitController.m_Entity.m_AttriManager.GetAttriResult(AttriType.QinYi);
				float num2 = (float)attriResult * unitController.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ZhenQiXiaoHaoReduce, attriResult);
				num -= num2;
			}
			if (num <= 0f)
			{
				num = 0f;
			}
			if (num != 0f)
			{
				unitController.OnMPChanged(-Mathf.RoundToInt(num), unitController);
			}
		}
	}
}
