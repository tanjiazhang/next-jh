using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ArtistrySystem : Singleton<ArtistrySystem>
{
	public class ReadItem
	{
		private long itemid;

		private int readCtn;

		private float readTime;

		public long Itemid => itemid;

		public bool Readable
		{
			get
			{
				float num = AppGame.Instance.GetGamePassTime() - readTime;
				if (readCtn < 10)
				{
					return num >= Tools.mMin * 24f * 60f;
				}
				return false;
			}
		}

		public ReadItem()
		{
		}

		public ReadItem(long itemid)
		{
			this.itemid = itemid;
			readCtn = 1;
			ResetCD();
		}

		public void Read()
		{
			readCtn++;
			ResetCD();
		}

		private void ResetCD()
		{
			readTime = AppGame.Instance.GetGamePassTime();
		}

		public void Save(JsonWriterWrap json)
		{
			json.WriteProperty("readitemid", itemid);
			json.WriteProperty("readCtn", readCtn);
			json.WriteProperty("readTime", readTime);
		}

		public void Load(JsonData json)
		{
			itemid = int.Parse(json["readitemid"].ToString());
			readCtn = int.Parse(json["readCtn"].ToString());
			readTime = float.Parse(json["readTime"].ToString());
		}

		public void EditorToolToResetReadTime()
		{
			readTime = -1f;
		}
	}

	public class PreachItem
	{
		public class AnswerItem
		{
			public string answer;

			public bool isanswer;

			public AnswerItem(string answer, bool isanswer)
			{
				this.answer = answer;
				this.isanswer = isanswer;
			}
		}

		public string question;

		public AnswerItem[] answers;

		public PreachItem(string question, AnswerItem[] answer)
		{
			this.question = question;
			answers = answer;
		}
	}

	private List<ReadItem> readItems = new List<ReadItem>();

	public const int MaxReadCtn = 10;

	public int LootID;

	public ArtistryLearnType LearnType { get; set; }

	public ArtistryType ArtType { get; set; }

	public Item Item { get; set; }

	public NpcEntity NpcEntity { get; set; }

	public int PreachGroupID { get; set; }

	public AttriType AttriType { get; set; }

	public int AddItemID { get; set; }

	public void Clear()
	{
		readItems.Clear();
		ReGenerateInstance();
	}

	public ReadItem GetReadItem(long itemid)
	{
		return readItems.Find((ReadItem value) => itemid == value.Itemid);
	}

	public bool Readable(int itemid)
	{
		return GetReadItem(itemid)?.Readable ?? true;
	}

	public void Read(long itemid)
	{
		ReadItem readItem = GetReadItem(itemid);
		if (readItem == null)
		{
			readItem = new ReadItem(itemid);
			readItems.Add(readItem);
		}
		else
		{
			readItem.Read();
		}
	}

	public PreachItem[] GetRandomPeaches(AttriType attriType, int groupid)
	{
		Dictionary<uint, RandomQuestion>.ValueCollection.Enumerator enumerator = RandomQuestion.mTemplateList.Values.GetEnumerator();
		List<RandomQuestion> list = new List<RandomQuestion>();
		if (attriType == AttriType.HpMax)
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.groupid == groupid)
				{
					list.Add(enumerator.Current);
				}
			}
		}
		else
		{
			while (enumerator.MoveNext())
			{
				if (((AttriType)enumerator.Current.attriType == attriType || enumerator.Current.attriType == 0) && enumerator.Current.groupid == groupid)
				{
					list.Add(enumerator.Current);
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType);
		int minInclusive;
		int num;
		if (attriResult >= 0 && attriResult < 250)
		{
			minInclusive = 1;
			num = 3;
		}
		else if (attriResult >= 250 && attriResult < 700)
		{
			minInclusive = 2;
			num = 5;
		}
		else
		{
			minInclusive = 3;
			num = 6;
		}
		int num2 = UnityEngine.Random.Range(minInclusive, num + 1);
		PreachItem[] array = new PreachItem[num2];
		List<int> list2 = new List<int>();
		for (int i = 0; i < num2; i++)
		{
			int num3 = UnityEngine.Random.Range(0, list.Count);
			while (list2.Contains(num3))
			{
				num3 = UnityEngine.Random.Range(0, list.Count);
			}
			list2.Add(num3);
			RandomQuestion randomQuestion = list[num3];
			PreachItem.AnswerItem[] array2 = new PreachItem.AnswerItem[4]
			{
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer1), isanswer: true),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer2), isanswer: false),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer3), isanswer: false),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer4), isanswer: false)
			};
			PreachItem.AnswerItem[] array3 = new PreachItem.AnswerItem[4];
			List<int> list3 = new List<int>();
			for (int j = 0; j < 4; j++)
			{
				num3 = UnityEngine.Random.Range(0, array2.Length);
				while (list3.Contains(num3))
				{
					num3 = UnityEngine.Random.Range(0, array2.Length);
				}
				list3.Add(num3);
				array3[j] = array2[num3];
			}
			array[i] = new PreachItem(Stringlang.GetStr(randomQuestion.question), array3);
		}
		return array;
	}

	public PreachItem[] GetPeachesByCount(AttriType attriType, int groupid, int count)
	{
		Dictionary<uint, RandomQuestion>.ValueCollection.Enumerator enumerator = RandomQuestion.mTemplateList.Values.GetEnumerator();
		List<RandomQuestion> list = new List<RandomQuestion>();
		if (attriType == AttriType.HpMax)
		{
			while (enumerator.MoveNext())
			{
				if ((AttriType)enumerator.Current.attriType == attriType && enumerator.Current.groupid == groupid)
				{
					list.Add(enumerator.Current);
				}
			}
		}
		else
		{
			while (enumerator.MoveNext())
			{
				if ((AttriType)enumerator.Current.attriType == attriType && enumerator.Current.groupid == groupid)
				{
					list.Add(enumerator.Current);
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		PreachItem[] array = new PreachItem[count];
		List<int> list2 = new List<int>();
		for (int i = 0; i < count; i++)
		{
			int num = UnityEngine.Random.Range(0, list.Count);
			while (list2.Contains(num))
			{
				num = UnityEngine.Random.Range(0, list.Count);
			}
			list2.Add(num);
			RandomQuestion randomQuestion = list[num];
			PreachItem.AnswerItem[] array2 = new PreachItem.AnswerItem[4]
			{
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer1), isanswer: true),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer2), isanswer: false),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer3), isanswer: false),
				new PreachItem.AnswerItem(Stringlang.GetStr(randomQuestion.answer4), isanswer: false)
			};
			PreachItem.AnswerItem[] array3 = new PreachItem.AnswerItem[4];
			List<int> list3 = new List<int>();
			for (int j = 0; j < 4; j++)
			{
				num = UnityEngine.Random.Range(0, array2.Length);
				while (list3.Contains(num))
				{
					num = UnityEngine.Random.Range(0, array2.Length);
				}
				list3.Add(num);
				array3[j] = array2[num];
			}
			array[i] = new PreachItem(Stringlang.GetStr(randomQuestion.question), array3);
		}
		return array;
	}

	public void Save(JsonWriterWrap json)
	{
		new List<int>();
		JsonWriterWrap jsonWriterWrap = json.NewJsonData("readItems");
		jsonWriterWrap.WriteObjectStart();
		for (int i = 0; i < readItems.Count; i++)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(i.ToString());
			jsonWriterWrap2.WriteObjectStart();
			readItems[i].Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData json)
	{
		if (!json.ContainsKey("readItems"))
		{
			return;
		}
		foreach (string key in json["readItems"].Keys)
		{
			if (!(key == "keys"))
			{
				ReadItem readItem = new ReadItem();
				readItem.Load(json["readItems"][key]);
				readItems.Add(readItem);
			}
		}
	}

	public void EditorToolToResetAllReadItemsToRead()
	{
		for (int i = 0; i < readItems.Count; i++)
		{
			readItems[i].EditorToolToResetReadTime();
		}
	}

	public void OpenPlant()
	{
	}

	public void OpenFish(long fishPoint)
	{
		AttriType attriType = AttriType.ChuiDiao;
		if ((from e in IdentityPrototype.mTemplateList
			where e.Value.type == (int)attriType && e.Value.level == 0
			select e.Value).FirstOrDefault() != null)
		{
			StuntPrototype stuntPrototype = (from e in StuntPrototype.GetByAttriType(attriType)
				where e.level == 0
				select e).FirstOrDefault();
			if (stuntPrototype != null && !WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(stuntPrototype.id))
			{
				MessageBox.Instance.Show(LocalString.xianxidechuidiao, null, confirmBtnOnly: true);
				return;
			}
		}
		if (!Tools.IsPlayerVigorEng(3))
		{
			Tools.ShowItemUsedPop(LocalString.nojingli);
			return;
		}
		ArtType = ArtistryType.Fish;
		(MainUILayer.Instance.PushForm("FishAndPlantView") as FishAndPlantView).SetDataOnOpen(ArtistryType.Fish, fishPoint);
	}

	public void OpenArtistryRead(AttriType attritype, Item item)
	{
		LearnType = ArtistryLearnType.Read;
		AttriType = attritype;
		Type typeFromHandle = typeof(AttriType);
		int num = (int)attritype;
		ArtType = (ArtistryType)Enum.Parse(typeFromHandle, num.ToString());
		Item = item;
		MainUILayer.Instance.PushForm("ArtistryView");
	}

	public void OpenArtistryLingWu(ArtistryLearnType learnType, int itemID)
	{
		LearnType = learnType;
		AddItemID = itemID;
		MainUILayer.Instance.PushForm("ArtistryView");
	}

	public void OpenArtistryDraw(ArtistryLearnType learnType, int lootID)
	{
		LearnType = learnType;
		LootID = lootID;
		MainUILayer.Instance.PushForm("ArtistryView");
	}

	public void OpenArtistryCompare(ArtistryLearnType learnType, AttriType attritype, NpcEntity npc)
	{
		LearnType = learnType;
		Type typeFromHandle = typeof(AttriType);
		int num = (int)attritype;
		ArtType = (ArtistryType)Enum.Parse(typeFromHandle, num.ToString());
		AttriType = attritype;
		if (attritype == AttriType.HpMax)
		{
			AttriType = Gift.GetNpcTendencyAttri(npc.guid);
		}
		NpcEntity = npc;
		MainUILayer.Instance.PushForm("ArtistryView");
	}

	public void OpenArtistryPreach(ArtistryLearnType learnType, AttriType attritype, int groupid, NpcEntity npc)
	{
		LearnType = learnType;
		Type typeFromHandle = typeof(AttriType);
		int num = (int)attritype;
		ArtType = (ArtistryType)Enum.Parse(typeFromHandle, num.ToString());
		AttriType = attritype;
		NpcEntity = npc;
		PreachGroupID = groupid;
		MainUILayer.Instance.PushForm("ArtistryView");
	}

	public void OpenArtistryPreach(AttriType attritype, int groupid, Action<bool> preachResultCallback = null)
	{
		LearnType = ArtistryLearnType.Preach;
		Type typeFromHandle = typeof(AttriType);
		int num = (int)attritype;
		ArtType = (ArtistryType)Enum.Parse(typeFromHandle, num.ToString());
		AttriType = attritype;
		PreachGroupID = groupid;
		(MainUILayer.Instance.PushForm("ArtistryView") as ArtistryView).preachResultCallback = preachResultCallback;
	}
}
