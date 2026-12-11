using Com.TheFallenGames.OSA.Core;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingYuZhuXuanRenHolder : BaseItemViewsHolder
{
	public ContentSizeFitter _ContentSizeFitter;

	public TextMeshProUGUI chouhengzhi;

	public TextMeshProUGUI name;

	public TextMeshProUGUI menpainame;

	public Image headicon;

	public Image bg;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public JingYuZhuXuanRenModel Model;

	public JingYuZhuXuanRenListAdapter Adapter;

	public override void CollectViews()
	{
		base.CollectViews();
		bg = root.GetComponent<Image>();
		chouhengzhi = root.GetChildComponentRecursively<TextMeshProUGUI>("chouhengzhi");
		name = root.GetChildComponentRecursively<TextMeshProUGUI>("name");
		menpainame = root.GetChildComponentRecursively<TextMeshProUGUI>("menpainame");
		headicon = root.GetChildComponentRecursively<Image>("headicon");
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet.On_MouseIn = OnMouseIn;
		PointerInOutClickComponnet.On_MouseOut = OnMouseOut;
		PointerInOutClickComponnet.On_MouseClick = OnMouseClick;
	}

	private void OnMouseOut(PointerEventData obj)
	{
	}

	private void OnMouseIn(PointerEventData obj)
	{
	}

	public void UpdateFromModel(JingYuZhuXuanRenModel model)
	{
		Model = model;
		NpcEntity npcEntity = model.m_NpcEntity;
		name.SetLocalText(npcEntity.GetNpcName());
		menpainame.SetLocalText(npcEntity.SectNameAll_NOS);
		chouhengzhi.SetLocalText(LocalString.hatevalue + Mathf.Abs(RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, npcEntity.guid)));
		if (npcEntity.m_NpcPrototypeBase != null)
		{
			headicon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			headicon.SetActivate(active: true);
		}
		else
		{
			headicon.SetActivate(active: false);
		}
		if (model.Selected)
		{
			bg.sprite = JingYuZhuXuanZeView.Instance.m_RenSelectImg;
		}
		else
		{
			bg.sprite = JingYuZhuXuanZeView.Instance.m_RenUnSelectImg;
		}
	}

	private void OnMouseClick(PointerEventData obj)
	{
		bool selected = Model.Selected;
		Adapter.SetAllUnSelect();
		Model.Selected = !selected;
		Adapter.ForceUpdateViewsHolderIfVisible(ItemIndex);
		JingYuZhuXuanZeView.Instance.OnRenSelect(Model.m_NpcEntity);
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = true;
		}
	}

	public override void UnmarkForRebuild()
	{
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}
}
