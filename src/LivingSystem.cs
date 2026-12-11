using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class LivingSystem : Singleton<LivingSystem>
{
	private LivingType skillType;

	private List<AssemblyData> target = new List<AssemblyData>();

	public Dictionary<LivingType, Dictionary<int, List<AssemblyData>>> preSkillGroup;

	public Dictionary<LivingType, List<AssemblyData>> dic_TypeAss;

	public static readonly int L_ELIXIR = 6;

	public static readonly int L_SMELT = 6;

	public static readonly int L_DAB = 6;

	public static readonly int L_SEW = 6;

	public static readonly int L_WINE = 6;

	public static readonly int L_COOK = 6;

	public static readonly int POINT_SUC = 5;

	public static readonly int POINT_LOST = POINT_SUC / POINT_SUC;

	public const int freshTime = 1000;

	public LivingView LivingView { get; set; }

	public GameObject TipObj { get; set; }

	public int MakeCount { get; set; }

	public AssemblyData clickedItem { get; set; }

	public LivingType SkillType => skillType;

	public List<AssemblyData> Target
	{
		get
		{
			return target;
		}
		private set
		{
		}
	}

	public NpcEntity Npc { get; set; }

	public bool SpecialNpc
	{
		get
		{
			if (Npc != null && Npc.m_NpcPrototype != null && Npc.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION)
			{
				return true;
			}
			return false;
		}
	}

	protected override void Init()
	{
		base.Init();
	}

	public void InitConfiguration()
	{
		preSkillGroup = new Dictionary<LivingType, Dictionary<int, List<AssemblyData>>>();
		dic_TypeAss = new Dictionary<LivingType, List<AssemblyData>>();
		Dictionary<int, AssemblyData>.ValueCollection.Enumerator enumerator = LivingAssemblyConfig.mTemplateList.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AssemblyData current = enumerator.Current;
			if (current.skillType <= LivingType.L_COOK)
			{
				if (!dic_TypeAss.ContainsKey(current.skillType))
				{
					dic_TypeAss.Add(current.skillType, new List<AssemblyData>());
				}
				dic_TypeAss[current.skillType].Add(current);
			}
			if ((!current.group.Contains("&") && int.Parse(current.group) < 0) || string.IsNullOrEmpty(current.group))
			{
				break;
			}
			LivingType key = current.skillType;
			if (!preSkillGroup.ContainsKey(key))
			{
				preSkillGroup.Add(key, new Dictionary<int, List<AssemblyData>>());
			}
			if (!string.IsNullOrEmpty(current.group) && !current.group.Equals("0"))
			{
				string[] array = current.group.Split('&');
				for (int i = 0; i < array.Length; i++)
				{
					int key2 = int.Parse(array[i]);
					if (!preSkillGroup[key].ContainsKey(key2))
					{
						preSkillGroup[key].Add(key2, new List<AssemblyData>());
					}
					preSkillGroup[key][key2].Add(current);
				}
			}
			else
			{
				if (!preSkillGroup[key].ContainsKey(0))
				{
					preSkillGroup[key].Add(0, new List<AssemblyData>());
				}
				preSkillGroup[key][0].Add(current);
			}
		}
	}

	public bool IsCurMaterialEgh(AssemblyData data, int curCtn = 1, bool test = false)
	{
		bool flag = true;
		if (curCtn <= 0)
		{
			flag = false;
		}
		else
		{
			foreach (KeyValuePair<long, int> element in data.elements)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(element.Key) < element.Value * curCtn)
				{
					flag = false;
					break;
				}
			}
		}
		if (!test)
		{
			MakeCount = (flag ? curCtn : MakeCount);
		}
		return flag;
	}

	public void ModifyVigor(int tValue)
	{
		WorldManager.Instance.m_PlayerEntity.m_UnitController.OnVigorChanged(tValue);
	}

	public void ModifyVigor(int tValue, long npcid)
	{
		WorldManager.Instance.m_PlayerEntity.m_UnitController.OnVigorChanged(tValue);
		if (RoleInteract.Instance != null && !RoleInteract.Instance.otherInteract.mbFromFeGe)
		{
			(WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_UnitController.OnVigorChanged(tValue, isNpc: true);
		}
	}

	public void UpdateVigor(long npcid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		if (npcEntity.IsChongWu() || npcEntity.IsJailNpc())
		{
			return;
		}
		if (PlayerQuest.mainQuestTimeSecond - npcEntity.enterGameTime >= 7200.0)
		{
			npcEntity.enterGameTime = PlayerQuest.mainQuestTimeSecond;
			npcEntity.m_UnitController.OnVigorChanged(1000, isNpc: true);
			List<UIItemData> itemByType = npcEntity.m_itemStorage.GetItemByType(5, 0);
			for (int i = 0; i < itemByType.Count; i++)
			{
				Item item = itemByType[i] as Item;
				if (item.m_pProtoId <= 68005)
				{
					npcEntity.m_itemStorage.RemoveItem(item, 1);
				}
			}
		}
		else
		{
			if (!(npcEntity.enterGameTime % 720.0 > PlayerQuest.mainQuestTimeSecond % 720.0))
			{
				return;
			}
			npcEntity.enterGameTime = PlayerQuest.mainQuestTimeSecond;
			npcEntity.m_UnitController.OnVigorChanged(1000, isNpc: true);
			List<UIItemData> itemByType2 = npcEntity.m_itemStorage.GetItemByType(5, 0);
			for (int j = 0; j < itemByType2.Count; j++)
			{
				Item item2 = itemByType2[j] as Item;
				if (item2.m_pProtoId <= 68005)
				{
					npcEntity.m_itemStorage.RemoveItem(item2, 1);
				}
			}
		}
	}

	public bool LearnedRecipe(int recipe)
	{
		return true;
	}

	public ItemEquip.EQUIP_SUBTYPE GetFirstEquipType()
	{
		int itemId = target[0].itemId;
		return (ItemEquip.EQUIP_SUBTYPE)ItemEquip.mTemplateList[itemId].subTypeId;
	}

	public void ItemDesTip(ItemPrototype prototype = null)
	{
		if (!(TipObj == null))
		{
			bool flag = prototype != null;
			if (flag)
			{
				TipObj.transform.Find("TxtName").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(prototype.nameId));
				TipObj.transform.Find("TxtDes").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(prototype.baseDescId));
			}
			TipObj.SetActive(flag);
		}
	}

	public void OpenLivingView(LivingType type, int groupid)
	{
		skillType = type;
		if (!preSkillGroup.ContainsKey(skillType) || !preSkillGroup[skillType].ContainsKey(groupid))
		{
			DebugManager.ExDebugLogErrorFormat("living_assemblyskill配置表未配置groupid为{0}的数据", groupid);
			return;
		}
		if (preSkillGroup.ContainsKey(skillType))
		{
			List<AssemblyData> list = new List<AssemblyData>();
			if (preSkillGroup[skillType].ContainsKey(0))
			{
				for (int i = 0; i < preSkillGroup[skillType][0].Count; i++)
				{
					list.Add(preSkillGroup[skillType][0][i]);
				}
			}
			if (groupid != 0)
			{
				for (int j = 0; j < preSkillGroup[skillType][groupid].Count; j++)
				{
					list.Add(preSkillGroup[skillType][groupid][j]);
				}
			}
			target = list;
		}
		if (Npc != null)
		{
			Npc.GetRecipes()?.ForEach(delegate(long e)
			{
				if (LivingAssemblyConfig.mTemplateList_Recipeid.ContainsKey(e))
				{
					AssemblyData assemblyData = LivingAssemblyConfig.mTemplateList_Recipeid[e];
					if (assemblyData != null && !target.Contains(assemblyData))
					{
						target.Add(assemblyData);
					}
				}
			});
		}
		MainUILayer.Instance.PushForm("LivingView");
	}

	public void OpenLivingView(LivingType type)
	{
		target.Clear();
		skillType = type;
		List<long> lst = WorldManager.Instance.m_PlayerEntity.GetRecipes();
		int num = 0;
		for (int i = 0; i < lst?.Count; i++)
		{
			if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(lst[i], out var value) && value.skillType == type)
			{
				num++;
				break;
			}
		}
		if (num <= 0)
		{
			string arg = LocalString.attriName_liandao;
			switch (type)
			{
			case LivingType.L_SMELT:
				arg = LocalString.duanzao;
				break;
			case LivingType.L_DAB:
				arg = LocalString.attriName_qiaoshou;
				break;
			case LivingType.L_SEW:
				arg = LocalString.attriName_fengren;
				break;
			case LivingType.L_WINE:
				arg = LocalString.attriName_niangjiu;
				break;
			case LivingType.L_COOK:
				arg = LocalString.attriName_cook;
				break;
			}
			Tools.MsgBox(string.Format(LocalString.nopeifang, arg), null, confirmBtnOnly: true);
			return;
		}
		List<AssemblyData> list = dic_TypeAss[type];
		int i2 = 0;
		while (i2 < lst?.Count)
		{
			AssemblyData assemblyData = list.Find((AssemblyData assemblyData2) => assemblyData2.recipeId == lst[i2]);
			if (assemblyData != null)
			{
				target.Add(assemblyData);
			}
			int num2 = i2 + 1;
			i2 = num2;
		}
		if (Npc != null)
		{
			Npc.GetRecipes()?.ForEach(delegate(long e)
			{
				if (LivingAssemblyConfig.mTemplateList_Recipeid.ContainsKey(e))
				{
					AssemblyData assemblyData2 = LivingAssemblyConfig.mTemplateList_Recipeid[e];
					if (assemblyData2 != null && !target.Contains(assemblyData2))
					{
						target.Add(assemblyData2);
					}
				}
			});
		}
		MainUILayer.Instance.PushForm("LivingView");
	}
}
