using SweetPotato;
using UnityEngine;

public class CreatePoolFunc
{
	public static BubblingBox CreateBubblingBox()
	{
		return FormManager.Instance.Create("BubblingBox", HintUILayer.Instance.gameObject) as BubblingBox;
	}

	public static PickItemTip CreatePickItemTip()
	{
		return FormManager.Instance.Create("unit_ItemInfo", HintUILayer.Instance.gameObject) as PickItemTip;
	}

	public static BubblingBoxOnlyOne CreateBubblingBoxOne()
	{
		return FormManager.Instance.Create("BubblingBoxOnlyOne", HintUILayer.Instance.gameObject) as BubblingBoxOnlyOne;
	}

	public static HeadTip CreateHeadTip()
	{
		HeadTip obj = FormManager.Instance.Create("UnitTip", null) as HeadTip;
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	public static void EnterFunc(Form t, bool isEnter)
	{
		UnityHelper.SetGameObjectLayer(t.gameObject, isEnter ? LayerManager.GetLayerUI() : LayerManager.GetLayerUnActive());
	}

	public static void EnterFuncHeadTip(Form t, bool isEnter)
	{
		UnityHelper.SetGameObjectLayer(t.gameObject, isEnter ? LayerMask.NameToLayer("Default") : FormManager.Instance.unActiveLayerMask);
	}

	public static void DeleteForm(Form t)
	{
		if (t != null && t.gameObject != null)
		{
			Object.Destroy(t.gameObject);
		}
	}
}
