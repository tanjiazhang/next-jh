using System.Collections.Generic;
using LitJson;
using SweetPotato;
using Unity.Profiling;

public class MiJiMgr
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	private Dictionary<int, List<UIItemData>> m_lstItemDir = new Dictionary<int, List<UIItemData>>();

	[MemoryInclude(false)]
	public MiJiGraphMgr m_graphMgr;

	private List<int> mijiIdList = new List<int>();

	private static readonly ProfilerMarker sInitLoad = new ProfilerMarker("MiJiMgr.InitLoad");

	public MiJiMgr(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		m_lstItemDir.Clear();
		m_graphMgr = new MiJiGraphMgr(this, unitEntity);
	}

	public bool Add(Item item)
	{
		if (item == null || item.GetItemPro() == null)
		{
			return false;
		}
		int result = 0;
		if (int.TryParse(item.GetItemPro().miscvalue2, out result))
		{
			if (!m_lstItemDir.ContainsKey(result))
			{
				m_lstItemDir.Add(result, new List<UIItemData>());
			}
			if (m_lstItemDir[result].Contains(item))
			{
				return false;
			}
			m_lstItemDir[result].Add(item);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("秘籍Item的misvalue2套路类型配置错误，ItemId:{0}", item.GetItemPro());
		}
		return true;
	}

	public void Load(JsonData data)
	{
		m_graphMgr.Load(data);
		if (data.Keys.Contains("mijiIdList"))
		{
			mijiIdList = JsonMapper.ToObject<List<int>>(data["mijiIdList"].ToString());
		}
	}

	public void InitLoad()
	{
		using (sInitLoad.Auto())
		{
			m_graphMgr.InitLoad();
			for (int i = 0; i < mijiIdList.Count; i++)
			{
				if (ItemPrototype.mTemplateList.ContainsKey(mijiIdList[i]))
				{
					Item item = new Item();
					item.m_pProtoId = mijiIdList[i];
					item.Create(ItemPrototype.mTemplateList[mijiIdList[i]]);
					Add(item);
				}
			}
			mijiIdList.Clear();
		}
	}

	public void Save(JsonWriterWrap data)
	{
		m_graphMgr.Save(data);
		List<long> list = new List<long>();
		foreach (KeyValuePair<int, List<UIItemData>> item2 in m_lstItemDir)
		{
			foreach (UIItemData item3 in item2.Value)
			{
				Item item = item3 as Item;
				list.Add(item.GetItemPro().itemId);
			}
		}
		if (list.Count > 0)
		{
			data.WritePropertyJson("mijiIdList", list);
		}
	}

	public bool HaveMiJi(long itemId)
	{
		bool result = false;
		foreach (KeyValuePair<int, List<UIItemData>> item in m_lstItemDir)
		{
			foreach (UIItemData item2 in item.Value)
			{
				if ((item2 as Item).GetItemPro().itemId == itemId)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public bool HaveMiJiByTaoLu(int taoluType)
	{
		return m_lstItemDir.ContainsKey(taoluType);
	}

	public List<UIItemData> GetMiJi(int taoluType, bool mbInculdeTongYong = true)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (m_lstItemDir.ContainsKey(taoluType))
		{
			foreach (UIItemData item in m_lstItemDir[taoluType])
			{
				list.Add(item);
			}
		}
		if (mbInculdeTongYong && taoluType != 4 && m_lstItemDir.ContainsKey(4))
		{
			foreach (UIItemData item2 in m_lstItemDir[4])
			{
				list.Add(item2);
			}
		}
		return list;
	}

	public void RemoveMiJi(long itemId)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
		if (itemPrototype == null || !m_lstItemDir.TryGetValue(int.Parse(itemPrototype.miscvalue2), out var value))
		{
			return;
		}
		Item item = null;
		foreach (UIItemData item3 in value)
		{
			if (item3 is Item item2 && item2.GetItemPro().itemId == itemPrototype.itemId)
			{
				m_lstItemDir[int.Parse(itemPrototype.miscvalue2)].Remove(item3);
				if (m_UnitEntity != null && m_UnitEntity.m_SpellManager != null)
				{
					m_UnitEntity.m_SpellManager.RemoveSpellByMiJi(itemId);
				}
				break;
			}
		}
	}
}
