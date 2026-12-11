using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelationMapNew : MonoSingleton<RelationMapNew>
{
	[SerializeField]
	private RelationLineNew prefabLine;

	[SerializeField]
	private RelationRoleNew prefabRole;

	[SerializeField]
	private Sprite[] nameImgSprites;

	public RelationRoleNew selfRole;

	private Transform contentTrans;

	private RectTransform scrollRect;

	private Vector3 startPos;

	public TextMeshProUGUI zoomText;

	private Transform npcui;

	private long guid;

	private float zoomSpeed = 3f;

	private Dictionary<DirectionType, RelationLineNew> dirLineDic = new Dictionary<DirectionType, RelationLineNew>();

	private Dictionary<RELATION_TYPE, List<uint>> npcRTsDic = new Dictionary<RELATION_TYPE, List<uint>>();

	private List<RelationRoleNew> totalRoles = new List<RelationRoleNew>();

	[NonSerialized]
	public bool initialized;

	private List<RelationLineNew> _lines = new List<RelationLineNew>();

	private Queue<RelationLineNew> _linePool = new Queue<RelationLineNew>();

	private Queue<RelationRoleNew> _rolePool = new Queue<RelationRoleNew>();

	private static RELATION_TYPE[] InitOrder = new RELATION_TYPE[11]
	{
		RELATION_TYPE.RT_ENEMY,
		RELATION_TYPE.RT_FRIEND,
		RELATION_TYPE.RT_SHIFU,
		RELATION_TYPE.RT_TUDI,
		RELATION_TYPE.RT_FATHER,
		RELATION_TYPE.RT_MOTHER,
		RELATION_TYPE.RT_MATE,
		RELATION_TYPE.RT_BROTHER,
		RELATION_TYPE.RT_SISTER,
		RELATION_TYPE.RT_SON,
		RELATION_TYPE.RT_DAUGHTER
	};

	public Dictionary<RELATION_TYPE_GROUP, List<RelationRoleNew>> itemDir = new Dictionary<RELATION_TYPE_GROUP, List<RelationRoleNew>>();

	[SerializeField]
	private List<RelationRoleNew> familyArray;

	[SerializeField]
	private List<RelationRoleNew> enemyArray;

	[SerializeField]
	private List<RelationRoleNew> friendArray;

	[SerializeField]
	private List<RelationRoleNew> shimenArray;

	[SerializeField]
	private RectTransform[] familyRect;

	[SerializeField]
	private RectTransform[] enemyRect;

	[SerializeField]
	private RectTransform[] friendRect;

	[SerializeField]
	private RectTransform[] shimenRect;

	public bool[] groupMax = new bool[4];

	[SerializeField]
	private XOtherTool[] btnList;

	public RectTransform m_CircleRoot;

	public RelationPanelNew m_RelationPanelNew;

	public Sprite NormalSP => nameImgSprites[0];

	public Sprite BlackSP => nameImgSprites[1];

	public Sprite GraySP => nameImgSprites[2];

	protected override void Awake()
	{
		base.Awake();
		contentTrans = base.transform.FindChildGameObjectRecursively("Content").transform;
		scrollRect = contentTrans.transform.parent.parent as RectTransform;
		npcui = selfRole.transform;
		startPos = selfRole.connectPos.transform.localPosition;
		for (int i = 0; i < familyRect.Length; i++)
		{
			RelationRoleNew item = UnityEngine.Object.Instantiate(prefabRole, familyRect[i]);
			familyArray.Add(item);
		}
		for (int j = 0; j < enemyRect.Length; j++)
		{
			RelationRoleNew item2 = UnityEngine.Object.Instantiate(prefabRole, enemyRect[j]);
			enemyArray.Add(item2);
		}
		for (int k = 0; k < friendRect.Length; k++)
		{
			RelationRoleNew item3 = UnityEngine.Object.Instantiate(prefabRole, friendRect[k]);
			friendArray.Add(item3);
		}
		for (int l = 0; l < shimenRect.Length; l++)
		{
			RelationRoleNew item4 = UnityEngine.Object.Instantiate(prefabRole, shimenRect[l]);
			shimenArray.Add(item4);
		}
		for (int m = 0; m < btnList.Length; m++)
		{
			Button btn = btnList[m]._button;
			btn.onClick.AddListener(delegate
			{
				OnCircleClick(btn.GetComponent<XOtherTool>().index);
			});
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_CircleRoot.SetActivate(active: false);
			m_RelationPanelNew.SetActivate(active: true);
		}
		else
		{
			m_CircleRoot.SetActivate(active: true);
			m_RelationPanelNew.SetActivate(active: false);
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(onMPEventHandler));
		for (int i = 0; i < totalRoles.Count; i++)
		{
			totalRoles[i].SetSelected(selected: false);
		}
	}

	private void OnCircleClick(int _index)
	{
		m_CircleRoot.SetActivate(active: false);
		m_RelationPanelNew.OnInit(guid, _index);
	}

	public void OnBack()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			m_CircleRoot.SetActivate(active: false);
			m_RelationPanelNew.SetActivate(active: true);
		}
		else
		{
			m_CircleRoot.SetActivate(active: true);
			m_RelationPanelNew.OnHide();
		}
	}

	public void OnScrollValueChange()
	{
	}

	private bool onMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.ON_RELATIONMAP_ROLEUI_CLICKED)
		{
			HideAllSelect();
		}
		return true;
	}

	public void HideAllSelect()
	{
		for (int i = 0; i < totalRoles.Count; i++)
		{
			totalRoles[i].SetSelected(selected: false);
		}
		selfRole.SetSelected(selected: false);
	}

	private void Update()
	{
		if (RectTransformUtility.RectangleContainsScreenPoint(scrollRect, Input.mousePosition, AppGame.Instance.uiCamera))
		{
			float y = Input.mouseScrollDelta.y;
			if (y != 0f)
			{
				float x = contentTrans.localScale.x;
				x += zoomSpeed * (y / Mathf.Abs(y)) * Time.deltaTime;
				x = Mathf.Clamp(x, 0.5f, 2f);
				contentTrans.localScale = Vector3.one * x;
				zoomText.SetLocalText($"{(int)(x * 100f)}%");
			}
		}
	}

	public void OnInit(long guid)
	{
		OnViewClose();
		contentTrans.localScale = Vector3.one * 0.75f;
		zoomText.SetLocalText($"{75}%");
		base.gameObject.SetActivate(active: true);
		this.guid = guid;
		ResetValue();
		for (int i = 0; i < InitOrder.Length; i++)
		{
			RELATION_TYPE rELATION_TYPE = InitOrder[i];
			List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(guid, rELATION_TYPE);
			if (relationShipByNpcId.Count != 0)
			{
				InstantiateRelationMapNew(rELATION_TYPE, relationShipByNpcId);
				npcRTsDic.Add(rELATION_TYPE, relationShipByNpcId);
			}
		}
		string iconName = (WorldManager.Instance.IsPlayer(guid) ? guid.ToString() : (WorldManager.Instance.GetEntity(guid) as NpcEntity).GetHeadIcon().ToString());
		selfRole.SetActivate(active: true);
		selfRole.portraitImg.sprite = Tools.GetIconSprite(IconType.IT_HEAD, iconName);
		LocalExtention.SetLocalText(text: (!WorldManager.Instance.IsPlayer(guid)) ? (WorldManager.Instance.GetEntity(guid) as NpcEntity).GetNpcName() : WorldManager.Instance.m_PlayerEntity.m_name, Text: selfRole.nameText, o: Array.Empty<object>());
		selfRole.introduceBtn.onClick.RemoveAllListeners();
		selfRole.introduceBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_guanxidian");
			for (int j = 0; j < totalRoles.Count; j++)
			{
				totalRoles[j].SetSelected(selected: false);
			}
			selfRole.SetSelected(selected: true);
		});
		for (int num = 0; num < totalRoles.Count; num++)
		{
			totalRoles[num].SetSelected(selected: false);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_RelationPanelNew.OnInit(guid);
		}
	}

	public List<RelationRoleNew> GetAttryByGroup(RELATION_TYPE_GROUP group)
	{
		return group switch
		{
			RELATION_TYPE_GROUP.RTG_ENEMY => enemyArray, 
			RELATION_TYPE_GROUP.RTG_FRIEND => friendArray, 
			RELATION_TYPE_GROUP.RTG_FAMILY => familyArray, 
			RELATION_TYPE_GROUP.RTG_SHIMEN => shimenArray, 
			_ => null, 
		};
	}

	private void InstantiateRelationMapNew(RELATION_TYPE currentRT, List<uint> roles)
	{
		if (roles == null || roles.Count == 0)
		{
			return;
		}
		for (int i = 0; i < roles.Count; i++)
		{
			RELATION_TYPE_GROUP groupByType = RelationShipManager.Instance.GetGroupByType(currentRT);
			if (groupMax[(int)groupByType])
			{
				continue;
			}
			List<RelationRoleNew> attryByGroup = GetAttryByGroup(groupByType);
			if (itemDir.TryGetValue(groupByType, out var value))
			{
				if (value.Count >= attryByGroup.Count)
				{
					groupMax[(int)groupByType] = true;
				}
			}
			else
			{
				itemDir.Add(groupByType, new List<RelationRoleNew>());
			}
			if (!groupMax[(int)groupByType])
			{
				int num = (int)roles[i];
				RelationRoleNew relationRoleNew = attryByGroup[i];
				relationRoleNew.OnInitNew(num, currentRT, guid);
				itemDir[groupByType].Add(relationRoleNew);
			}
		}
	}

	private void ResetValue()
	{
		if (npcRTsDic.Count != 0)
		{
			npcRTsDic.Clear();
		}
		foreach (KeyValuePair<RELATION_TYPE_GROUP, List<RelationRoleNew>> item in itemDir)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				item.Value[i].SetActivate(active: false);
			}
		}
		itemDir.Clear();
		for (int j = 0; j < groupMax.Length; j++)
		{
			groupMax[j] = false;
		}
	}

	private void SetContentLayoutAfterInit()
	{
		for (int i = 0; i < _lines.Count; i++)
		{
			_lines[i].transform.SetAsFirstSibling();
		}
		for (int j = 0; j < totalRoles.Count; j++)
		{
			totalRoles[j].transform.SetAsFirstSibling();
		}
		npcui.transform.SetAsLastSibling();
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		foreach (RelationRoleNew totalRole in totalRoles)
		{
			RectTransform component = totalRole.GetComponent<RectTransform>();
			float b = component.anchoredPosition.x - component.rect.width * component.pivot.x;
			float b2 = component.anchoredPosition.x + component.rect.width * component.pivot.x;
			float b3 = component.anchoredPosition.y + component.rect.height * component.pivot.y;
			float b4 = component.anchoredPosition.y - component.rect.height * component.pivot.y;
			num = Mathf.Min(num, b);
			num2 = Mathf.Max(num2, b2);
			num3 = Mathf.Max(num3, b3);
			num4 = Mathf.Min(num4, b4);
		}
		float num5 = 2f * Mathf.Max(Mathf.Abs(num2), Mathf.Abs(num));
		float num6 = 2f * Mathf.Max(Mathf.Abs(num3), Mathf.Abs(num4));
		contentTrans.GetComponent<RectTransform>().sizeDelta = new Vector2(num5 + 100f, num6 + 100f);
		scrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 0.5f;
		scrollRect.GetComponent<ScrollRect>().horizontalNormalizedPosition = 0.5f;
		scrollRect.GetComponent<ScrollRect>().scrollSensitivity = 0f;
	}

	public void OnViewClose()
	{
		initialized = false;
		if (_lines.Count > 0)
		{
			for (int i = 0; i < _lines.Count; i++)
			{
				_lines[i].SetActivate(active: false);
				_lines[i].Tag = string.Empty;
				_linePool.Enqueue(_lines[i]);
			}
			_lines.Clear();
		}
		if (totalRoles.Count > 0)
		{
			for (int j = 0; j < totalRoles.Count; j++)
			{
				totalRoles[j].SetActivate(active: false);
				_rolePool.Enqueue(totalRoles[j]);
			}
			totalRoles.Clear();
		}
		dirLineDic.Clear();
		if (AppGame.Instance.m_MobileTest)
		{
			m_CircleRoot.SetActivate(active: false);
			m_RelationPanelNew.SetActivate(active: true);
		}
		else
		{
			m_CircleRoot.SetActivate(active: true);
			m_RelationPanelNew.SetActivate(active: false);
		}
	}
}
