using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class FaceModelView : MonoBehaviour
{
	public ScreenShotFaceParam faceParam;

	public FaceSetAdapter m_Adapter;

	public TextMeshProUGUI text_Title;

	public TextMeshProUGUI text_Description;

	public TextMeshProUGUI text_Effect;

	public Item m_Item;

	public RectTransform viewRect;

	public float[] scaleList;

	public float[] positonList;

	public Vector3[] LRVec3;

	private List<Item> itemList = new List<Item>();

	public RectTransform clickMask;

	public bool firstEnter = true;

	public bool SetFace;

	public UnityAction faceAction;

	public CustomFaceInfo waitSetInfo;

	public void OnInit()
	{
		itemList.Clear();
		string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
		List<string> list = new List<string>();
		for (int i = 0; i < modelItemList.Length; i++)
		{
			list.Add(modelItemList[i]);
		}
		for (int j = 0; j < modelItemList.Length; j++)
		{
			int num = int.Parse(modelItemList[j]);
			Item item = new Item();
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
			item.Create(itemPrototype);
			if (DLC_Prototype.allItems.Contains(num))
			{
				itemList.Add(item);
			}
		}
		itemList.Insert(0, null);
		if (!AppGame.Instance.m_MobileTest)
		{
			List<FaceSetAdapterModle> items = itemList.Select((Item e) => new FaceSetAdapterModle(e)).ToList();
			m_Adapter.SetItems(items);
		}
		OnSelect(faceParam.setView.curItem);
		OnRefreshInfo();
		firstEnter = false;
	}

	public void OnSelect(Item _item)
	{
		m_Item = _item;
		OnRefreshInfo();
	}

	public void OnSelect(FaceModelItem _item)
	{
		OnSelect(_item.m_Item);
	}

	public void OnRefreshInfo()
	{
		PlayerController.Instance.HideWeaponSfx();
		PlayerController.Instance.DestoryWeaponSfx();
		if (m_Item == null)
		{
			viewRect.SetActivate(active: false);
			if (firstEnter || PlayerController.Instance.m_PlayerEntity.modelClothesId == WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId)
			{
				return;
			}
			if (SetFace)
			{
				faceParam.Save();
				waitSetInfo = PlayerController.Instance.m_PlayerEntity.GetCurFaceInfo().Clone();
				faceAction = delegate
				{
					PlayerController.Instance.m_PlayerEntity.SetCurFaceInfo(waitSetInfo);
					PlayerController.Instance.SetFaceInfo();
				};
			}
			PlayerController.Instance.ClearShiZhuangFromItemEquip();
			PlayerController.Instance.m_PlayerEntity.modelClothesId = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId;
			StartCoroutine(WaitRefreshFaceInfo());
			return;
		}
		viewRect.SetActivate(!AppGame.Instance.m_MobileTest);
		text_Title.SetLocalText(m_Item.Name_NOS);
		text_Description.SetLocalText(m_Item.Description_NOS);
		ItemPrototype itemPro = m_Item.GetItemPro();
		int.TryParse(itemPro.miscvalue2, out var result);
		string text = "";
		if (result != 0)
		{
			SpellEffect infoById = SpellEffect.GetInfoById(result);
			if (infoById != null && Tools.IsStrAvailable(Stringlang.GetStr(infoById.buffdescription)))
			{
				text = string.Format(LocalString.geteffect, Stringlang.GetStr(infoById.buffname), Stringlang.GetStr(infoById.buffdescription));
			}
		}
		text_Effect.SetLocalText(LocalString.geteffecttitle + text);
		if (firstEnter)
		{
			return;
		}
		if (SetFace)
		{
			faceParam.Save();
			waitSetInfo = PlayerController.Instance.m_PlayerEntity.GetCurFaceInfo().Clone();
			faceAction = delegate
			{
				PlayerController.Instance.m_PlayerEntity.SetCurFaceInfo(waitSetInfo);
				PlayerController.Instance.SetFaceInfo();
			};
		}
		PlayerController.Instance.ApplyShiZhuangFromItemEquip(m_Item);
		PlayerController.Instance.m_PlayerEntity.modelClothesId = int.Parse(itemPro.miscvalue1);
		StartCoroutine(WaitRefreshFaceInfo());
	}

	private IEnumerator WaitRefreshFaceInfo()
	{
		PlayerController instance = PlayerController.Instance;
		yield return StartCoroutine(instance.WaitRefreshFaceInfo());
		faceAction?.Invoke();
		faceAction = null;
		faceParam.faceNodes.Clear();
		faceParam.Init();
		MPEventArgs args = new MPEventArgs(MPETypes.FaceSetItemRefresh);
		MPEventManager.Instance.AddNewEvent(args);
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 4)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idle_5");
		}
	}

	public static string GetEffectDes(Item item)
	{
		int.TryParse(item.GetItemPro().miscvalue2, out var result);
		string text = "";
		if (result != 0)
		{
			SpellEffect infoById = SpellEffect.GetInfoById(result);
			if (infoById != null && Tools.IsStrAvailable(Stringlang.GetStr(infoById.buffdescription)))
			{
				text = string.Format(LocalString.geteffect, Stringlang.GetStr(infoById.buffname), Stringlang.GetStr(infoById.buffdescription));
			}
		}
		return LocalString.geteffecttitle2 + text;
	}
}
