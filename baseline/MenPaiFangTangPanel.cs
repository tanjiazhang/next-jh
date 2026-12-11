using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiFangTangPanel : MonoBehaviour
{
	[Header("Main")]
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Button btn_Quest;

	[Space]
	[SerializeField]
	private Toggle[] toggle_Type;

	[SerializeField]
	private RectTransform toogleContent;

	[SerializeField]
	private XOtherTool[] btnList;

	[SerializeField]
	private RectTransform effectRect;

	public MenPaiPeiFangListAdapter m_MenPaiPeiFangListAdapter;

	[Space]
	[SerializeField]
	private GameObject rightRoot;

	public Image itemIcon;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Des;

	public Button btn_AddNpc;

	public Image icon;

	public Sprite sp_Null;

	public GameObject nameGO;

	public TextMeshProUGUI txt_NpcName;

	public TextMeshProUGUI txt_XiaoHao;

	public Button btn_OK;

	[Header("Quest")]
	public Button btn_CloseQuestPanel;

	[SerializeField]
	private GameObject panel_Quest;

	public MenPaiQuestItem[] questItemList;

	public MenPaiQuestInfo m_Info;

	private MenPaiView BaseView;

	private int[] xiaohaoList = new int[3];

	private long npcid;

	private int count;

	public LivingType livingType;

	private List<AssemblyData> assemblyDatas = new List<AssemblyData>();

	private MenPaiPeiFangListAdapterModle selectData;

	private List<MenPaiQuest> menPaiQuests = new List<MenPaiQuest>();

	private void Awake()
	{
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		btn_Quest.onClick.AddListener(EnterQuest);
		btn_AddNpc.onClick.AddListener(OnClickAddNpc);
		btn_OK.onClick.AddListener(OnOKClick);
		btn_CloseQuestPanel.onClick.AddListener(delegate
		{
			panel_Quest.SetActivate(active: false);
		});
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		panel_Quest.SetActivate(active: false);
		livingType = LivingType.L_SMELT;
		if (livingType == (LivingType)0)
		{
			livingType = LivingType.L_ELIXIR;
		}
		OnInit(livingType);
		toggle_Type[(int)(livingType - 1)].SetIsOnWithoutNotify(value: true);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	public bool ProcessEscKey()
	{
		if (panel_Quest.activeSelf)
		{
			panel_Quest.SetActivate(active: false);
			return false;
		}
		OnButtonCloseClick();
		return true;
	}

	public void RefreshItem()
	{
		for (int i = 0; i < menPaiQuests.Count; i++)
		{
			questItemList[i].OnInit(menPaiQuests[i]);
		}
	}

	public void HideAllItem()
	{
		for (int i = 0; i < questItemList.Length; i++)
		{
			questItemList[i].UnSelect();
		}
	}

	public void EnterQuest()
	{
		panel_Quest.SetActivate(active: true);
		List<MenPaiQuest> list = (menPaiQuests = MenPaiView.Instance.GetQuestByGroup(MenPaiQuestGroupType.坊堂));
		for (int i = 0; i < questItemList.Length; i++)
		{
			questItemList[i].SetActivate(active: false);
		}
		for (int j = 0; j < list.Count; j++)
		{
			questItemList[j].OnInit(list[j]);
		}
		RefreshItem();
		if (list.Count > 0)
		{
			questItemList[0].OnClick();
			m_Info.SetActivate(active: true);
		}
		else
		{
			m_Info.SetActivate(active: false);
		}
	}

	public void OnInit(LivingType _livingType)
	{
		livingType = _livingType;
		List<long> recipes = new List<long>();
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		List<long> recipes2 = WorldManager.Instance.m_PlayerEntity.GetRecipes();
		for (int i = 0; i < recipes2?.Count; i++)
		{
			if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(recipes2[i], out var value) && value.skillType == livingType)
			{
				recipes.Add(recipes2[i]);
			}
		}
		if (Singleton<LivingSystem>.Instance.dic_TypeAss.TryGetValue(livingType, out var value2))
		{
			assemblyDatas = value2.Where((AssemblyData e) => recipes.Contains(e.recipeId) && LivingAssemblyConfig.mTemplateList_Recipeid.ContainsKey(e.recipeId) && LivingAssemblyConfig.mTemplateList_Recipeid[e.recipeId].skillType == livingType).ToList();
		}
		RefreshList();
	}

	public void OnSelectItem(MenPaiPeiFangListAdapterModle data)
	{
		selectData = data;
		RefreshJoinNpc(0L);
		RefreshItemDes();
		SetInput(ItemPrototype.GetItemPrototype(data.data.itemId).quality > MenPaiView.Instance.GetBuildInfo(MenPaiBuildType.天工坊).fabricationLevel);
	}

	public void RefreshItemDes()
	{
		itemIcon.sprite = ItemPrototype.GetIcon(selectData.proto);
		txt_Name.SetLocalText(Stringlang.GetStr(selectData.proto.nameId));
		txt_Des.SetLocalText(Stringlang.GetStr(selectData.proto.baseDescId));
		for (int i = 0; i < xiaohaoList.Length; i++)
		{
			xiaohaoList[i] = 0;
		}
		xiaohaoList[0] = (int)((float)selectData.data.money * 1.5f);
		int num = 0;
		foreach (KeyValuePair<long, int> item3 in selectData.data.mainMaterial)
		{
			Item item = new Item();
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item3.Key);
			item.Create(itemPrototype);
			num += (int)((float)(GetLivingValue(item) * item3.Value) * 1.5f);
		}
		foreach (KeyValuePair<long, int> item4 in selectData.data.fixedMaterial)
		{
			Item item2 = new Item();
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(item4.Key);
			item2.Create(itemPrototype2);
			num += (int)((float)(GetLivingValue(item2) * item4.Value) * 1.5f);
		}
		xiaohaoList[selectData.m_Item.IsEquip_NOS ? 1 : 2] = num;
		int curAttri = MenPaiView.Instance.GetCurAttri(MenPaiAttriType.资金);
		string text = ((curAttri >= xiaohaoList[0]) ? $"<color=#3AD67C>{-xiaohaoList[0]}</color>" : $"<color=#FF0000>{-xiaohaoList[0]}</color>");
		int curAttri2 = MenPaiView.Instance.GetCurAttri(MenPaiAttriType.矿石);
		string text2 = ((curAttri2 >= xiaohaoList[1]) ? $"<color=#3AD67C>{-xiaohaoList[1]}</color>" : $"<color=#FF0000>{-xiaohaoList[1]}</color>");
		int curAttri3 = MenPaiView.Instance.GetCurAttri(MenPaiAttriType.药粮);
		string text3 = ((curAttri3 >= xiaohaoList[2]) ? $"<color=#3AD67C>{-xiaohaoList[2]}</color>" : $"<color=#FF0000>{-xiaohaoList[2]}</color>");
		txt_XiaoHao.SetLocalText(string.Format(LocalString.resources, curAttri, text, curAttri2, text2, curAttri3, text3));
	}

	private int GetLivingValue(Item m_Item)
	{
		int id = m_Item.m_Level + 1;
		int quality = m_Item.m_Quality;
		int result = 0;
		switch (quality)
		{
		case 0:
			result = MenPaiLivingRatio.GetInfoByID(id).quality1;
			break;
		case 1:
			result = MenPaiLivingRatio.GetInfoByID(id).quality2;
			break;
		case 2:
			result = MenPaiLivingRatio.GetInfoByID(id).quality3;
			break;
		case 3:
			result = MenPaiLivingRatio.GetInfoByID(id).quality4;
			break;
		case 4:
			result = MenPaiLivingRatio.GetInfoByID(id).quality5;
			break;
		}
		return result;
	}

	public void OnLiveTypeSelect(int index)
	{
		OnInit((LivingType)index);
	}

	private void OnClickAddNpc()
	{
		MenPaiView.Instance.SelectQuestWorker();
	}

	public void RefreshJoinNpc(long _npcId)
	{
		npcid = _npcId;
		if (npcid == 0L)
		{
			icon.sprite = sp_Null;
			nameGO.SetActivate(active: false);
			return;
		}
		nameGO.SetActivate(active: true);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid, mbFromUI: true) as NpcEntity;
		icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
		txt_NpcName.SetLocalText(npcEntity.GetNpcName());
	}

	private void SetInput(bool res)
	{
		btn_OK.interactable = res;
	}

	public void RefreshList(int index = 0)
	{
		bool flag = livingType == LivingType.L_SMELT || livingType == LivingType.L_DAB || livingType == LivingType.L_SEW;
		toogleContent.SetActivate(flag);
		int num = 0;
		int num2 = 0;
		if (flag)
		{
			int num3 = 0;
			string[] array = null;
			switch (livingType)
			{
			case LivingType.L_SMELT:
				num3 = 5;
				array = LocalStringArray.WEAPON_DES;
				break;
			case LivingType.L_DAB:
				num3 = 4;
				array = LocalStringArray.BALDRIC_DES;
				break;
			case LivingType.L_SEW:
				num3 = 3;
				array = LocalStringArray.ARMOR_DES;
				break;
			}
			switch (livingType)
			{
			case LivingType.L_SMELT:
				num = 1;
				num2 = 0;
				break;
			case LivingType.L_DAB:
				num = 3;
				num2 = 40;
				break;
			case LivingType.L_SEW:
				num = 2;
				num2 = 20;
				break;
			}
			num2 += index;
			for (int i = 0; i < btnList.Length; i++)
			{
				btnList[i].SetActivate(active: false);
			}
			for (int j = 0; j < num3; j++)
			{
				btnList[j].SetActivate(active: true);
				btnList[j]._Text.SetLocalText(array[j]);
			}
		}
		effectRect.DOLocalMoveX(btnList[index].transform.localPosition.x, 0.075f).SetUpdate(isIndependentUpdate: true);
		List<AssemblyData> list = new List<AssemblyData>();
		for (int k = 0; k < assemblyDatas.Count; k++)
		{
			if (flag)
			{
				bool flag2 = false;
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(assemblyDatas[k].itemId);
				if (itemPrototype != null)
				{
					if (livingType == LivingType.L_DAB && index == 3 && itemPrototype.type == 4)
					{
						flag2 = true;
					}
					ItemEquip entry = ItemEquip.GetEntry(assemblyDatas[k].itemId);
					if (entry != null && entry.partTypeId == num && entry.subTypeId == num2)
					{
						flag2 = true;
					}
				}
				if (!flag2 || assemblyDatas[k].isshenbin == 1)
				{
					continue;
				}
			}
			list.Add(assemblyDatas[k]);
		}
		List<MenPaiPeiFangListAdapterModle> list2 = list.Select((AssemblyData e) => new MenPaiPeiFangListAdapterModle(e)).ToList();
		list2.Sort((MenPaiPeiFangListAdapterModle a, MenPaiPeiFangListAdapterModle b) => (a.level >= b.level) ? 1 : (-1));
		if (list2.Count > 0)
		{
			m_MenPaiPeiFangListAdapter.SetActivate(active: true);
			m_MenPaiPeiFangListAdapter.SetItems(list2);
			m_MenPaiPeiFangListAdapter.AutoSelectFirst();
			rightRoot.SetActivate(active: true);
		}
		else
		{
			rightRoot.SetActivate(active: false);
			m_MenPaiPeiFangListAdapter.SetActivate(active: false);
		}
	}

	private bool CheckMaterial()
	{
		bool result = true;
		List<int> list = new List<int>
		{
			MenPaiView.Instance.GetCurAttri(MenPaiAttriType.资金),
			MenPaiView.Instance.GetCurAttri(MenPaiAttriType.矿石),
			MenPaiView.Instance.GetCurAttri(MenPaiAttriType.药粮)
		};
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] < xiaohaoList[i])
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private int TalentEffectByFabrication(int _type)
	{
		List<MenPaiTalent> talentByWorkType = PlayerController.Instance.m_PlayerEntity.GetMenPai().GetTalentByWorkType(MenPaiTalentTriggerType.进行打造, MenPaiQuestGroupType.坊堂);
		int num = 100;
		for (int i = 0; i < talentByWorkType.Count; i++)
		{
			string[] array = talentByWorkType[i].value.Split('|');
			int.TryParse(array[0], out var result);
			if (result == 0)
			{
				if (array[1].Contains(_type.ToString()))
				{
					int.TryParse(array[2], out var result2);
					num += result2;
				}
			}
			else
			{
				_ = 1;
			}
		}
		return num;
	}

	private void OnMaterialRemove()
	{
		ModifyAttriByType(MenPaiAttriType.资金, xiaohaoList[0]);
		ModifyAttriByType(MenPaiAttriType.矿石, xiaohaoList[1]);
		ModifyAttriByType(MenPaiAttriType.药粮, xiaohaoList[2]);
	}

	private void ModifyAttriByType(MenPaiAttriType _type, int _basevalue)
	{
		int num = TalentEffectByFabrication((int)_type);
		int num2 = _basevalue;
		num2 = (int)((float)num2 * ((float)num / 100f));
		MenPaiView.Instance.ModAttri(_type, -num2);
	}

	public void OnOKClick()
	{
		if (!CheckMaterial())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied);
			return;
		}
		if (!(WorldManager.Instance.GetEntity(npcid) is NpcEntity))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.fengpeipeople);
			return;
		}
		OnMaterialRemove();
		MenPaiQuest menPaiQuest = new MenPaiQuest();
		menPaiQuest.protypeId = (int)(livingType + 10000);
		menPaiQuest.curNumber = count;
		menPaiQuest.npcId = npcid;
		menPaiQuest.StartFabrication(livingType);
		menPaiQuest.rewards2 = new int[3]
		{
			1,
			selectData.data.itemId,
			1
		};
		MenPaiView.MenPaiEntity.QuestManager.AddQuest(MenPaiQuestGroupType.坊堂, menPaiQuest);
		RefreshJoinNpc(0L);
		RefreshItemDes();
	}
}
