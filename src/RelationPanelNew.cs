using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class RelationPanelNew : MonoBehaviour
{
	[SerializeField]
	private RelationAdapter m_Adpater;

	[SerializeField]
	private XToggle xToggleGroup;

	[SerializeField]
	private XToggle xToggleType;

	public XToggle xToggleNpc;

	public RELATION_TYPE_GROUP group;

	public int haoganType;

	[SerializeField]
	private string[] groupTitles;

	[SerializeField]
	private string[] typeTitles;

	private long guid;

	public RelationRoleNew selectedItem;

	public Image img_Nil;

	public bool fromLearnView;

	public RelationInteractType m_InteractType;

	public TMP_InputField m_InputField;

	public Button btn_Find;

	public TextMeshProUGUI txt_Title;

	public List<GameObject> keytips;

	private RelationShipManager manager => RelationShipManager.Instance;

	public void Awake()
	{
		if (!(m_InputField != null))
		{
			return;
		}
		m_InputField.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				btn_Find.interactable = false;
				Tools.MsgBox(LocalString.inputillegle, null, confirmBtnOnly: true);
				m_InputField.text = PlayerController.Instance.m_PlayerEntity.GetNpcName();
			}
			else
			{
				if (Tools.IsStrAvailable(newStr))
				{
					btn_Find.interactable = true;
				}
				else
				{
					btn_Find.interactable = false;
				}
				OnHaoGanClick(haoganType);
			}
		});
		btn_Find.onClick.AddListener(delegate
		{
			OnHaoGanClick(haoganType);
		});
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.E))
		{
			OnShowInfo();
		}
		else if (Input.GetKeyDown(KeyCode.Q))
		{
			HaoGanHandle();
		}
		else if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (fromLearnView)
			{
				MonoSingleton<RelationMapNew>.Instance.OnBack();
			}
			else
			{
				RoleInteract.Instance.ShowOrHideRelationPanel(_show: false, 0L);
			}
		}
		if (keytips == null)
		{
			return;
		}
		foreach (GameObject keytip in keytips)
		{
			keytip.SetActivate(!WorldManager.Instance.IsShouBingMode);
		}
	}

	public void OnInit(long _guid, int __group = 0, int _type = 0, RelationInteractType _interactType = RelationInteractType.DiHui)
	{
		guid = _guid;
		group = (RELATION_TYPE_GROUP)__group;
		haoganType = _type;
		this.SetActivate(active: true);
		m_InteractType = _interactType;
		if (!fromLearnView)
		{
			string[] titles = new string[2]
			{
				LocalString.myrelation,
				LocalString.hisrelation
			};
			XToggle.HandlerExeFunc[] funcs = new XToggle.HandlerExeFunc[2] { OnClickTarget, OnClickTarget };
			xToggleNpc.Init(titles, funcs, 0, XToggleSwapType.切换);
			txt_Title.SetLocalText((m_InteractType == RelationInteractType.DiHui) ? LocalString.dihui : LocalString.talk2);
		}
		XToggle.HandlerExeFunc[] funcs2 = new XToggle.HandlerExeFunc[4] { OnRelationClick, OnRelationClick, OnRelationClick, OnRelationClick };
		string[] titles2 = new string[4]
		{
			LocalString.relationGroupType_1,
			LocalString.relationGroupType_2,
			LocalString.relationGroupType_3,
			LocalString.relationGroupType_4
		};
		xToggleGroup.Init(titles2, funcs2, __group);
		OnRelationClick(__group);
	}

	public bool OnClickTarget(int _index)
	{
		OnRelationClick((int)group);
		return true;
	}

	public bool OnRelationClick(int _index)
	{
		group = (RELATION_TYPE_GROUP)_index;
		haoganType = 0;
		SetHaoGan();
		OnSetItems();
		return true;
	}

	public bool OnHaoGanClick(int _index)
	{
		haoganType = _index;
		OnSetItems();
		return true;
	}

	public void SetHaoGan()
	{
		XToggle.HandlerExeFunc[] funcs = new XToggle.HandlerExeFunc[5] { OnHaoGanClick, OnHaoGanClick, OnHaoGanClick, OnHaoGanClick, OnHaoGanClick };
		int num = 0;
		num = ((group != RELATION_TYPE_GROUP.RTG_ENEMY) ? 1 : 0);
		for (int i = 1; i < LocalStringArray.m_HaoGanDes.GetLength(1); i++)
		{
			typeTitles[i] = LocalStringArray.m_HaoGanDes[num, i];
		}
		typeTitles[0] = LocalString.title_all;
		xToggleType.Init(typeTitles, funcs, haoganType, XToggleSwapType.文字变色);
	}

	public void OnSetItems()
	{
		selectedItem = null;
		List<uint> list = new List<uint>();
		List<RELATION_TYPE> listByGroup = manager.GetListByGroup(group);
		List<RelationAdapterModle> list2 = new List<RelationAdapterModle>();
		long num = (fromLearnView ? guid : ((xToggleNpc.curSelectedIndex == 0) ? WorldManager.Instance.m_PlayerEntity.guid : guid));
		for (int i = 0; i < listByGroup.Count; i++)
		{
			RELATION_TYPE rELATION_TYPE = listByGroup[i];
			list = manager.GetRelationShipByNpcId(num, rELATION_TYPE);
			bool flag = !fromLearnView && Tools.IsStrAvailable(m_InputField.text);
			for (int j = 0; j < list.Count; j++)
			{
				int num2 = (int)list[j];
				if ((fromLearnView || (num2 != guid && num2 != PlayerController.Instance.guid && WorldManager.Instance.GetEntity(num2) is NpcEntity npcEntity && !npcEntity.IsDead() && (!flag || npcEntity.GetNpcName().Contains(m_InputField.text)))) && (haoganType == 0 || Mathf.CeilToInt((float)Mathf.Abs(RelationShipManager.Instance.GetHaoganValue(num, num2)) / 25f) == haoganType))
				{
					list2.Add(new RelationAdapterModle(num2, rELATION_TYPE, num));
				}
			}
		}
		m_Adpater.SetItems(list2);
		img_Nil.SetActivate(list2.Count == 0);
	}

	public void OnSelect(RelationRoleNew item)
	{
		if (fromLearnView)
		{
			selectedItem = item;
			OnShowInfo();
			return;
		}
		if (selectedItem == item && (AppGame.Instance.m_MobileTest || WorldManager.Instance.IsSteamDeck))
		{
			HaoGanHandle();
		}
		selectedItem = item;
	}

	public void HaoGanHandle()
	{
		if (selectedItem == null)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 20)
		{
			Tools.ShowItemUsedPop(LocalString.no20jingli);
			return;
		}
		int _npcId = selectedItem.guid;
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity) || npcEntity.IsDead())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantopman);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -20);
		List<int> randomTalks = new List<int>();
		bool res = Tools.GetRandomResult(50, 0, 100);
		if (res)
		{
			if (m_InteractType == RelationInteractType.TanLun)
			{
				randomTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_TanLunNpc_Suc);
			}
			else if (m_InteractType == RelationInteractType.DiHui)
			{
				randomTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_DiHuiNpc_Suc);
			}
		}
		else if (m_InteractType == RelationInteractType.TanLun)
		{
			randomTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_TanLunNpc_Fail);
		}
		else if (m_InteractType == RelationInteractType.DiHui)
		{
			randomTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_DiHuiNpc_Fail);
		}
		List<Dialoguelist> list = MenPaiZhongMenDaBiManager.CombineRandomDialogue(randomTalks, npcEntity);
		if (list == null)
		{
			return;
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			npcChatView.SetDialogueState();
		}
		else
		{
			npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		}
		npcChatView.OnDialogClose = delegate
		{
			int num = 0;
			switch (m_InteractType)
			{
			case RelationInteractType.TanLun:
				num = 30;
				if (res)
				{
					manager.ModifyHaoganValue(guid, WorldManager.Instance.m_PlayerEntity.guid, num);
					manager.ModifyHaoganValue(_npcId, WorldManager.Instance.m_PlayerEntity.guid, num);
					manager.ModifyHaoganValue(guid, _npcId, num);
				}
				break;
			case RelationInteractType.DiHui:
				num = -30;
				if (res)
				{
					manager.ModifyHaoganValue(_npcId, guid, num);
					manager.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, guid, -num);
				}
				else
				{
					manager.ModifyHaoganValue(guid, WorldManager.Instance.m_PlayerEntity.guid, num);
				}
				break;
			}
			this.SetActivate(active: false);
		};
		npcChatView.ShowRandomDialogue(list, guid);
		RoleInteract.Instance.DisableInteract();
	}

	public void OnShowInfo()
	{
		if (!(selectedItem == null))
		{
			selectedItem.OnShowInfo();
		}
	}

	public void OnHide()
	{
		this.SetActivate(active: false);
	}
}
