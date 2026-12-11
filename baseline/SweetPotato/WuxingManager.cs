using UnityEngine;

namespace SweetPotato;

public class WuxingManager : MonoBehaviour
{
	public static WuxingManager Instance;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void DealWuxing(UnitController caster, UnitController target, WuxingType castWuxingType)
	{
		DealCasterInfluence(caster, castWuxingType);
		DealTargetInfluence(target, castWuxingType);
		caster.SetWuxingType(castWuxingType);
	}

	private void DealCasterInfluence(UnitController caster, WuxingType castWuxingType)
	{
		if (caster.curWuxingType != WuxingType.NONE)
		{
			int num = castWuxingType - caster.curWuxingType;
			if (num < 0)
			{
				num += 5;
			}
			switch (num)
			{
			case 0:
				caster.AddWuxingLay();
				break;
			case 1:
			case 2:
			case 3:
			case 4:
				break;
			}
		}
	}

	private void DealTargetInfluence(UnitController target, WuxingType castWuxingType)
	{
		_ = target.curWuxingType;
	}
}
