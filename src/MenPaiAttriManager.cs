using System.Collections.Generic;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class MenPaiAttriManager
{
	private MenPaiEntity m_MenPai;

	public int needInitCount;

	public int curInitCount;

	public int Money;

	public int AnDing;

	public int FanRong;

	public int MingSheng;

	public Dictionary<int, int> m_AttriDir = new Dictionary<int, int>();

	public double lastTimeRewards;

	private Dictionary<MenPaiAttriType, List<int>> m_AttriUpperLimitDict = new Dictionary<MenPaiAttriType, List<int>>
	{
		{
			MenPaiAttriType.商业,
			new List<int> { 7836, 25420, 69380, 126904 }
		},
		{
			MenPaiAttriType.矿业,
			new List<int> { 3768, 12560, 27632, 45216 }
		},
		{
			MenPaiAttriType.农业,
			new List<int> { 3768, 12560, 27632, 45216 }
		},
		{
			MenPaiAttriType.繁荣,
			new List<int> { 100, 244, 460, 748, 1200 }
		},
		{
			MenPaiAttriType.名声,
			new List<int> { 960, 8736, 26880, 57240, 96000 }
		},
		{
			MenPaiAttriType.安定,
			new List<int> { 100 }
		},
		{
			MenPaiAttriType.人数,
			new List<int> { 1172 }
		},
		{
			MenPaiAttriType.技业,
			new List<int> { 1172 }
		},
		{
			MenPaiAttriType.巧匠,
			new List<int> { 1172 }
		},
		{
			MenPaiAttriType.天工,
			new List<int> { 1172 }
		}
	};

	private Dictionary<MenPaiAttriType, List<int>> m_AttriIncomeDict = new Dictionary<MenPaiAttriType, List<int>>
	{
		{
			MenPaiAttriType.商业,
			new List<int> { 160, 280, 432, 600, 800 }
		},
		{
			MenPaiAttriType.矿业,
			new List<int> { 40, 70, 108, 150, 200 }
		},
		{
			MenPaiAttriType.农业,
			new List<int> { 120, 210, 324, 450, 600 }
		}
	};

	private static readonly ProfilerMarker sOnAttriGrowUp = new ProfilerMarker("MenPaiAttri.OnAttriGrowUp");

	public MenPaiAttriManager(MenPaiEntity menPai)
	{
		m_MenPai = menPai;
	}

	public void ResetAttri()
	{
		if (m_AttriDir.Count == 0)
		{
			for (int i = 0; i < 14; i++)
			{
				m_AttriDir.Add(i, 0);
			}
			InitBaseAttri();
		}
	}

	public void ClearAttri()
	{
		m_AttriDir.Clear();
	}

	public void Update()
	{
		if (lastTimeRewards == 0.0)
		{
			lastTimeRewards = AppGame.Instance.GetRealPassTime();
		}
		int num = Mathf.CeilToInt((float)((double)AppGame.Instance.GetRealPassTime() - lastTimeRewards) / 60f) - 1;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				AddShouRu();
			}
			lastTimeRewards = AppGame.Instance.GetRealPassTime();
		}
	}

	public void OnAttriGrowUp()
	{
		using (sOnAttriGrowUp.Auto())
		{
			ModifyAttri(MenPaiAttriType.商业, Random.Range(900, 2800));
			ModifyAttri(MenPaiAttriType.矿业, Random.Range(360, 1000));
			ModifyAttri(MenPaiAttriType.农业, Random.Range(360, 1100));
			ModifyAttri(MenPaiAttriType.繁荣, Random.Range(8, 25));
			ModifyAttri(MenPaiAttriType.名声, Random.Range(639, 2000));
			ModifyAttri(MenPaiAttriType.人数, Random.Range(3, 9));
			ModifyAttri(MenPaiAttriType.安定, Random.Range(4, 12));
			int buildLevelByType = m_MenPai.GetBuildLevelByType(MenPaiBuildType.城池);
			ModifyAttri(MenPaiAttriType.资金, Random.Range(400 * buildLevelByType + 300, 1200 * buildLevelByType + 900));
			ModifyAttri(MenPaiAttriType.药粮, Random.Range(300 * buildLevelByType + 150, 900 * buildLevelByType + 300));
			ModifyAttri(MenPaiAttriType.矿石, Random.Range(180 * buildLevelByType + 75, 400 * buildLevelByType + 150));
			m_MenPai.CheckChengChiLevelUp();
		}
	}

	public void AddShouRu()
	{
		AddAttriRewards(MenPaiAttriType.商业);
		AddAttriRewards(MenPaiAttriType.矿业);
		AddAttriRewards(MenPaiAttriType.农业);
	}

	public int GetCurMaxValueByType(MenPaiAttriType _type, int addValue = 0)
	{
		int curLevelByType = GetCurLevelByType(_type, addValue);
		return m_AttriUpperLimitDict[_type][curLevelByType];
	}

	public int GetCurLevelByType(MenPaiAttriType _type, int addValue = 0)
	{
		int num = GetCurAttri(_type) + addValue;
		int num2 = 0;
		for (int i = 0; i < m_AttriUpperLimitDict[_type].Count && num >= m_AttriUpperLimitDict[_type][i]; i++)
		{
			num2++;
		}
		return Mathf.Clamp(num2, 0, m_AttriUpperLimitDict[_type].Count - 1);
	}

	private void AddAttriRewards(MenPaiAttriType _type)
	{
		int curIncome = GetCurIncome(_type);
		switch (_type)
		{
		case MenPaiAttriType.商业:
			ModifyAttri(MenPaiAttriType.资金, curIncome);
			break;
		case MenPaiAttriType.矿业:
			ModifyAttri(MenPaiAttriType.矿石, curIncome);
			break;
		case MenPaiAttriType.农业:
			ModifyAttri(MenPaiAttriType.药粮, curIncome);
			break;
		}
	}

	public int GetCurIncome(MenPaiAttriType _type)
	{
		int curLevelByType = GetCurLevelByType(_type);
		return m_AttriIncomeDict[_type][curLevelByType];
	}

	public void InitBaseAttri()
	{
		ModifyAttri(MenPaiAttriType.矿石, 2400);
		ModifyAttri(MenPaiAttriType.药粮, 2400);
		ModifyAttri(MenPaiAttriType.商业, 4800);
		ModifyAttri(MenPaiAttriType.安定, 90);
		ModifyAttri(MenPaiAttriType.繁荣, 80);
		ModifyAttri(MenPaiAttriType.人数, 50);
	}

	public int GetCurAttri(MenPaiAttriType type)
	{
		if (!m_AttriDir.ContainsKey((int)type))
		{
			m_AttriDir.Add((int)type, 0);
		}
		if (type == MenPaiAttriType.门人)
		{
			m_AttriDir[(int)type] = m_MenPai.MenRenCount;
		}
		else
		{
			int maxAttri = GetMaxAttri(type);
			if (maxAttri != 0)
			{
				m_AttriDir[(int)type] = Mathf.Clamp(m_AttriDir[(int)type], 0, maxAttri);
			}
		}
		return m_AttriDir[(int)type];
	}

	public void ModifyAttri(MenPaiAttriType type, int value)
	{
		if (type < MenPaiAttriType.Count)
		{
			if (!m_AttriDir.ContainsKey((int)type))
			{
				m_AttriDir.Add((int)type, 0);
			}
			m_AttriDir[(int)type] += value;
			if (m_AttriDir[(int)type] < 0)
			{
				m_AttriDir[(int)type] = 0;
			}
			int maxAttri = GetMaxAttri(type);
			if (maxAttri != 0)
			{
				m_AttriDir[(int)type] = Mathf.Clamp(m_AttriDir[(int)type], 0, maxAttri);
			}
			if (MPEventManager.Instance != null)
			{
				MPEventArgs args = new MPEventArgs(MPETypes.MenPaiAttri);
				MPEventManager.Instance.AddNewEvent(args);
			}
		}
	}

	public int GetMaxAttri(MenPaiAttriType type)
	{
		MenPaiBuildProtype menPaiBuildProtype = null;
		int result = 0;
		switch (type)
		{
		case MenPaiAttriType.安定:
			result = 100;
			break;
		case MenPaiAttriType.繁荣:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.杏林堂);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.fanrong;
			}
			break;
		case MenPaiAttriType.名声:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.云霄殿);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.mingsheng;
			}
			break;
		case MenPaiAttriType.人数:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.聚贤房);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.people;
			}
			break;
		case MenPaiAttriType.门人:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.云霄殿);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.fabricationLevel;
			}
			break;
		case MenPaiAttriType.资金:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.云霄殿);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.anding;
			}
			break;
		case MenPaiAttriType.矿石:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.云霄殿);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.fanrong;
			}
			break;
		case MenPaiAttriType.药粮:
			menPaiBuildProtype = m_MenPai.GetCurBuildInfo(MenPaiBuildType.云霄殿);
			if (menPaiBuildProtype != null)
			{
				result = menPaiBuildProtype.mingsheng;
			}
			break;
		}
		return result;
	}

	public bool IsMenRenFull()
	{
		return GetCurAttri(MenPaiAttriType.门人) >= GetMaxAttri(MenPaiAttriType.门人);
	}

	public void Save(JsonWriterWrap jsonData)
	{
		if (m_AttriDir.Count > 0)
		{
			JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("m_AttriManager");
			jsonWriterWrap.WriteObjectStart();
			jsonWriterWrap.WritePropertyJson("m_AttriDir", m_AttriDir);
			jsonWriterWrap.WriteProperty("needInitCount", needInitCount);
			jsonWriterWrap.WriteProperty("curInitCount", curInitCount);
			jsonWriterWrap.WriteEndObject();
		}
	}

	public void Load(JsonData jsonData)
	{
		m_AttriDir.Clear();
		JsonData jsonData2 = jsonData["m_AttriManager"];
		if (jsonData2.ContainsKey("m_AttriDir"))
		{
			m_AttriDir = JsonMapper.ToObject<Dictionary<int, int>>(jsonData2["m_AttriDir"].ToString());
		}
		if (jsonData2.ContainsKey("needInitCount"))
		{
			needInitCount = (int)jsonData2["needInitCount"];
		}
		if (jsonData2.ContainsKey("curInitCount"))
		{
			curInitCount = (int)jsonData2["curInitCount"];
		}
	}
}
