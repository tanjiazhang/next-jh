using System.Collections.Generic;
using System.Text.RegularExpressions;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MenPaiShopStoreData
{
	public Dictionary<int, List<MenPaiShopStoreItemData>> shopProtoDir = new Dictionary<int, List<MenPaiShopStoreItemData>>();

	public long shopid;

	public double freshTime;

	public double initTime;

	public void Init(long shopId)
	{
		shopid = shopId;
		shopProtoDir.Clear();
		List<ShopProto> byGroupId = ShopProto.GetByGroupId(shopId);
		foreach (ShopProto item3 in byGroupId)
		{
			if (!shopProtoDir.ContainsKey(item3.level))
			{
				shopProtoDir.Add(item3.level, new List<MenPaiShopStoreItemData>());
			}
			MenPaiShopStoreItemData item = new MenPaiShopStoreItemData(item3);
			shopProtoDir[item3.level].Add(item);
		}
		initTime = PlayerQuest.mainQuestTimeSecond;
		freshTime = ((byGroupId.Count == 0) ? 2000 : byGroupId[0].refreshtime);
		foreach (KeyValuePair<int, List<MenPaiShopStoreItemData>> item4 in shopProtoDir)
		{
			int num = 0;
			List<MenPaiShopStoreItemData> list = new List<MenPaiShopStoreItemData>();
			item4.Value.Sort(delegate(MenPaiShopStoreItemData v1, MenPaiShopStoreItemData v2)
			{
				if (v1.shopProto.type == v2.shopProto.type)
				{
					return 0;
				}
				return (v1.shopProto.type <= v2.shopProto.type) ? 1 : (-1);
			});
			for (int num2 = 0; num2 < item4.Value.Count && item4.Value[num2].shopProto.type != 0; num2++)
			{
				num++;
				list.Add(item4.Value[num2]);
			}
			if (item4.Value.Count > 0)
			{
				int num3 = ((item4.Value.Count < 24) ? item4.Value.Count : 24);
				num3 = ((num3 > 6) ? Random.Range(6, num3) : item4.Value.Count);
				while (list.Count < num3)
				{
					MenPaiShopStoreItemData item2 = item4.Value[Random.Range(num, item4.Value.Count)];
					list.Add(item2);
					item4.Value.Remove(item2);
				}
				item4.Value.Clear();
				item4.Value.AddRange(list);
			}
		}
	}

	public bool CheckFresh()
	{
		return (double)(float)(PlayerQuest.mainQuestTimeSecond - initTime) >= freshTime;
	}

	public float GetRefreshRemainTime()
	{
		float num = (float)(PlayerQuest.mainQuestTimeSecond - initTime);
		return Mathf.Max((float)(freshTime - (double)num), 0f);
	}

	public void OnBuyItem(MenPaiShopStoreItemData data, int count)
	{
		data.count -= count;
		data.item.SetOverlap(data.count);
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("shopid", shopid);
		data.WriteProperty("freshTime", freshTime);
		data.WriteProperty("initTime", initTime);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("shopProtoDir");
		jsonWriterWrap.WriteObjectStart();
		foreach (KeyValuePair<int, List<MenPaiShopStoreItemData>> item in shopProtoDir)
		{
			list.Add(item.Key);
			list2.Clear();
			for (int i = 0; i < item.Value.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData($"{item.Key}and{i}");
				jsonWriterWrap2.WriteObjectStart();
				item.Value[i].Save(jsonWriterWrap2);
				list2.Add(i);
				jsonWriterWrap2.WriteEndObject();
			}
			jsonWriterWrap.WritePropertyJson($"{item.Key}count", list2);
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		shopid = (int)jsonData["shopid"];
		freshTime = double.Parse(jsonData["freshTime"].ToString());
		initTime = double.Parse(jsonData["initTime"].ToString());
		shopProtoDir.Clear();
		List<int> list = new List<int>();
		foreach (string key in jsonData["shopProtoDir"].Keys)
		{
			string text = ExtractLeadingNumbers(key);
			if (!string.IsNullOrEmpty(text) && !list.Contains(int.Parse(text)))
			{
				list.Add(int.Parse(text));
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			shopProtoDir.Add(list[i], new List<MenPaiShopStoreItemData>());
			List<int> list2 = JsonMapper.ToObject<List<int>>(jsonData["shopProtoDir"][$"{list[i]}count"].ToString());
			for (int j = 0; j < list2.Count; j++)
			{
				MenPaiShopStoreItemData menPaiShopStoreItemData = new MenPaiShopStoreItemData();
				menPaiShopStoreItemData.Load(jsonData["shopProtoDir"][$"{list[i]}and{list2[j]}"]);
				shopProtoDir[list[i]].Add(menPaiShopStoreItemData);
			}
		}
	}

	private string ExtractLeadingNumbers(string input)
	{
		Match match = Regex.Match(input, "^\\d+");
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Value;
	}
}
