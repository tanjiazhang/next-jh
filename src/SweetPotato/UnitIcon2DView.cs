using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class UnitIcon2DView : Form
{
	public List<SingleUnitIcon2D> unitIconsList = new List<SingleUnitIcon2D>();

	public GameObject m_Template;

	private static float m_ShowDis = 30f;

	private Canvas canvas;

	public List<UnitHead> unitHeads = new List<UnitHead>();

	public RectTransform rect;

	protected override void Awake()
	{
		base.Awake();
		unitIconsList = new List<SingleUnitIcon2D>();
		canvas = GetComponent<Canvas>();
		rect = GetComponent<RectTransform>();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UNITICON2D;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		foreach (SingleUnitIcon2D unitIcons in unitIconsList)
		{
			if (unitIcons != null && unitIcons.gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(unitIcons.gameObject);
			}
		}
		unitIconsList.Clear();
	}

	[Obsolete]
	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID((int)args.UID);
			if (singleUnitIconsByGUID == null)
			{
				return true;
			}
			switch (args.Type)
			{
			case MPETypes.SHOW_HP_CHANGE:
				singleUnitIconsByGUID.OnShowHpSlider(mbShow: true);
				break;
			case MPETypes.GANG_NAME:
				if (WorldManager.Instance.IsPlayer((int)args.UID))
				{
					singleUnitIconsByGUID.ShowGangName();
				}
				else
				{
					singleUnitIconsByGUID.SetCustomGangName();
				}
				break;
			case MPETypes.SHOW_STORE_DAMAGE:
				singleUnitIconsByGUID.OnShowStoreDamageSlider((int)args.Params[0], (int)args.Params[1], mbShow: true);
				break;
			case MPETypes.SHOW_HU_DUN_SLIDER:
				singleUnitIconsByGUID.OnShowQiDunSlider((int)args.Params[0], (int)args.Params[1], (int)args.Params[2], mbShow: true);
				break;
			case MPETypes.CHOOSE_CREATURE:
				singleUnitIconsByGUID.OnShowHpSlider(mbShow: true, (int)args.Params[0]);
				singleUnitIconsByGUID.OnShowName(mbShow: true, (int)args.Params[0]);
				break;
			case MPETypes.UNCHOOSE_CREATURE:
			{
				float time = 0f;
				if (args.Params.Count >= 2)
				{
					time = (float)args.Params[1];
					singleUnitIconsByGUID.OnShowName(mbShow: true);
				}
				else
				{
					singleUnitIconsByGUID.OnShowName(mbShow: false, (int)args.Params[0]);
				}
				singleUnitIconsByGUID.OnShowHpSlider(mbShow: false, (int)args.Params[0], time);
				break;
			}
			case MPETypes.UPDATE_DAMAGE_HP:
				singleUnitIconsByGUID.OnShowDamage((int)args.Params[0]);
				break;
			}
			return true;
		}
		return false;
	}

	public void InitSingleUnitIcons(int guid, bool zteston = true)
	{
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (!(null == unit))
		{
			GameObject obj = UnityEngine.Object.Instantiate(m_Template);
			obj.transform.SetParent(base.transform, worldPositionStays: false);
			SingleUnitIcon2D component = obj.GetComponent<SingleUnitIcon2D>();
			unitIconsList.Add(component);
			component.Init(guid);
			UpdateUnitIcons(component);
			if (zteston)
			{
				component.SetZTestOn();
			}
			SetIconCamera();
		}
	}

	public void RemoveUnitIcon(int guid)
	{
		SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID(guid);
		if (singleUnitIconsByGUID != null)
		{
			unitIconsList.Remove(singleUnitIconsByGUID);
			UnityEngine.Object.Destroy(singleUnitIconsByGUID.gameObject);
		}
	}

	public SingleUnitIcon2D GetSingleUnitIconsByGUID(long guid)
	{
		foreach (SingleUnitIcon2D unitIcons in unitIconsList)
		{
			UnitController unit = WorldManager.Instance.GetUnit(unitIcons.Guid);
			if (unit != null && guid == unit.m_Entity.guid)
			{
				return unitIcons;
			}
		}
		return null;
	}

	public bool IsClosePaoPao(int guid)
	{
		SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID(guid);
		if (singleUnitIconsByGUID != null)
		{
			return singleUnitIconsByGUID.IsClosePaoPao;
		}
		return true;
	}

	public void SetClosePaoPao(int guid)
	{
		SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID(guid);
		if (!(singleUnitIconsByGUID == null))
		{
			singleUnitIconsByGUID.IsClosePaoPao = true;
		}
	}

	public void OnShowTalkPaoPao(long guid, Dialoguelist dialog, bool mbJustStart = true, int sourceDlgId = 0, UnitController unit = null)
	{
		SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID(guid);
		if (!(singleUnitIconsByGUID == null))
		{
			singleUnitIconsByGUID.IsStopPaoPao = false;
			if (mbJustStart)
			{
				singleUnitIconsByGUID.IsClosePaoPao = false;
			}
			if (unit == null && WorldManager.Instance.m_Dir.ContainsKey(guid))
			{
				unit = WorldManager.Instance.m_Dir[guid] as UnitController;
			}
			singleUnitIconsByGUID.OnShowTalkPaoPao(dialog, sourceDlgId, unit);
		}
	}

	public void OnStopTalkPaoPao(int guid)
	{
		SingleUnitIcon2D singleUnitIconsByGUID = GetSingleUnitIconsByGUID(guid);
		if (!(singleUnitIconsByGUID == null))
		{
			singleUnitIconsByGUID.IsStopPaoPao = true;
		}
	}

	private void UpdateUnitIcons(SingleUnitIcon2D item)
	{
		if (item == null)
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(item.Guid))
		{
			item.OnShowHeadBar(mbShow: true);
			item.OnShowTalkPaoPao(mbShow: true);
			return;
		}
		bool mbShow = false;
		UnitEntity entity = WorldManager.Instance.GetEntity(item.Guid);
		if (entity != null)
		{
			mbShow = entity.isActive;
		}
		UnitController unit = WorldManager.Instance.GetUnit(item.Guid);
		if (unit != null)
		{
			mbShow = unit.m_MeshComponent.m_isShowName;
		}
		item.OnShowHeadBar(mbShow);
		item.OnShowTalkPaoPao(mbShow);
	}

	public void SetIconCamera()
	{
		if (canvas != null && canvas.worldCamera != Camera.main)
		{
			canvas.worldCamera = Camera.main;
		}
	}

	protected new void Update()
	{
		if (FormManager.Instance == null)
		{
			return;
		}
		for (int i = 0; i < unitIconsList.Count; i++)
		{
			if (unitIconsList[i] != null)
			{
				UpdateUnitIcons(unitIconsList[i]);
			}
		}
		for (int num = unitHeads.Count - 1; num >= 0; num--)
		{
			if (unitHeads[num] != null && unitHeads[num].Target != null && unitHeads[num].parent != null)
			{
				Vector3 vector = Camera.main.WorldToScreenPoint(unitHeads[num].GetPos());
				AppGame.ScreenPointToLocalPointInRectangle(rect, vector, out var localPoint);
				unitHeads[num].parent.transform.localPosition = localPoint;
			}
			else
			{
				if (unitHeads[num].parent != null)
				{
					UnitHead.PushPool(unitHeads[num].parent);
				}
				unitHeads.RemoveAt(num);
			}
		}
	}

	private void LateUpdate()
	{
	}

	public void Push(UnitHead go)
	{
		if (!unitHeads.Contains(go))
		{
			go.parent.transform.SetParent(base.transform);
			unitHeads.Add(go);
		}
	}

	public void Pop(UnitHead go)
	{
		if (unitHeads.Contains(go))
		{
			unitHeads.Remove(go);
		}
	}
}
