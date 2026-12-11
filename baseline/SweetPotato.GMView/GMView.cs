using System;
using System.Collections.Generic;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.GMView;

public class GMView : Form
{
	public Button CloseBtn;

	public Button 修改属性btn;

	public TMP_InputField 属性Input;

	public TMP_InputField 值Input;

	public Button 传送NPCBTN;

	public TMP_InputField NpcIdInput;

	public Button 传送坐标BTN;

	public TMP_InputField X;

	public TMP_InputField Y;

	public TMP_InputField Z;

	public Button 飞鸽添加Btn;

	public TMP_InputField 飞鸽好友GUIDText;

	public Button 部分物品Btn;

	public Button 所有合成物Btn;

	public Button 数值浮动Btn;

	public Button 特殊词条Btn;

	public Button 无消耗Btn;

	public Button 数量增加Btn;

	public Button 逐个添加Btn;

	public Button 一次添加Btn;

	public Button 最高品质Btn;

	public TMP_InputField 添加NpcIdText;

	public TMP_InputField 物品IdText;

	public TMP_InputField 物品NumText;

	public TMP_InputField 物品QualityText;

	public TMP_InputField 物品LevelText;

	public TMP_InputField 物品词条Text;

	public TMP_InputField m_BatchCreateItemStartItemId;

	public TMP_InputField m_BatchCreateItemEndItemId;

	public TMP_InputField m_BatchCreateItemNum;

	public Button m_BatchCreateItemOneByOneBtn;

	public Button m_BatchCreateItemOneTimeBtn;

	public Button 接取任务Btn;

	public Button 完成任务Btn;

	public Button 执行脚本Btn;

	public TMP_InputField 接取任务Input;

	public TMP_InputField 脚本Input;

	public Button 传送到任务目标地点Btn;

	public Button 隐藏所有UIBtn;

	public Button Btn_CheckDlc;

	public Button Btn_GM;

	public TMP_InputField GmTEXT;

	public new void Awake()
	{
		CloseBtn.onClick.AddListener(OnCloseClick);
		修改属性btn.onClick.AddListener(XiuGaiShuXing);
		传送NPCBTN.onClick.AddListener(ChuanSongNpc);
		传送坐标BTN.onClick.AddListener(ChuanSongZuoBiao);
		飞鸽添加Btn.onClick.AddListener(FeiGeHaoYouAdd);
		部分物品Btn.onClick.AddListener(BuFenWuPing);
		所有合成物Btn.onClick.AddListener(SuoYouHeChengWu);
		数值浮动Btn.onClick.AddListener(ShuZhiFuDong);
		特殊词条Btn.onClick.AddListener(TeShuCiTiao);
		无消耗Btn.onClick.AddListener(WuXiaoHao);
		数量增加Btn.onClick.AddListener(ShuLiangZhengJia);
		逐个添加Btn.onClick.AddListener(ZhuGeTianJia);
		一次添加Btn.onClick.AddListener(YiCiTianJia);
		m_BatchCreateItemOneByOneBtn.onClick.AddListener(BatchCreateItemOneByOne);
		m_BatchCreateItemOneTimeBtn.onClick.AddListener(BatchCreateItemOneTime);
		最高品质Btn.onClick.AddListener(ZuiGaoPingZhi);
		接取任务Btn.onClick.AddListener(JieQuRenWu);
		完成任务Btn.onClick.AddListener(WanChengRenWu);
		执行脚本Btn.onClick.AddListener(执行脚本BtnClick);
		传送到任务目标地点Btn.onClick.AddListener(传送到任务目标地点BtnClick);
		隐藏所有UIBtn.onClick.AddListener(隐藏所有UIBtnClick);
		Btn_GM.onClick.AddListener(ClickGM);
	}

	public void ClickGM()
	{
		GmManager.ExecuteCmd(GmTEXT.text);
	}

	private void 隐藏所有UIBtnClick()
	{
		Form.m_GMForceHide = !Form.m_GMForceHide;
		Close();
	}

	private void 传送到任务目标地点BtnClick()
	{
		if (PlayerController.Instance != null && PlayerHintComponent.Instance != null && PlayerHintComponent.Instance.m_targetPos != Vector3.zero)
		{
			PlayerController.Instance.SetPosition(PlayerHintComponent.Instance.m_targetPos);
		}
	}

	private void 执行脚本BtnClick()
	{
		if (int.TryParse(脚本Input.text, out var result))
		{
			AutomatScriptManager.Instance.ExeScript((uint)result, null, AutomatScript.ScriptType.ST_NONE);
		}
	}

	private void WanChengRenWu()
	{
		if (int.TryParse(接取任务Input.text, out var result))
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(result, isForceFinish: true, isForceFinishAllCondition: true);
		}
	}

	private void JieQuRenWu()
	{
		if (int.TryParse(接取任务Input.text, out var _))
		{
			if (QuestPrototype.GetInfoById(AppGame.Instance.AcceptQuestId).questType == QUEST_TYPE.QUEST_TYPE_MAIN)
			{
				WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[0].Clear();
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(AppGame.Instance.AcceptQuestId);
		}
	}

	private void ZuiGaoPingZhi()
	{
		int.Parse(添加NpcIdText.text);
		int num = int.Parse(物品IdText.text);
		int num2 = int.Parse(物品NumText.text);
		int.Parse(物品QualityText.text);
		int.Parse(物品LevelText.text);
		_ = 物品词条Text.text;
		if (num > 0 && num2 > 0)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
			if (BaseProbability.mTemplateList.TryGetValue(itemPrototype.quality, out var _))
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2, mbPopMsgBox: true, 0, 4)?.CreateData(4, 6);
			}
		}
	}

	private void YiCiTianJia()
	{
		try
		{
			int.Parse(添加NpcIdText.text);
			int num = int.Parse(物品IdText.text);
			int num2 = int.Parse(物品NumText.text);
			int.Parse(物品QualityText.text);
			int.Parse(物品LevelText.text);
			_ = 物品词条Text.text;
			if (num > 0 && num2 > 0)
			{
				ItemPrototype.GetItemPrototype(num);
				int probabilityById = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(num).quality);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2, mbPopMsgBox: true, 0, probabilityById)?.CreateData(probabilityById);
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
	}

	private void ZhuGeTianJia()
	{
		int num = int.Parse(添加NpcIdText.text);
		int num2 = int.Parse(物品IdText.text);
		int num3 = int.Parse(物品NumText.text);
		int num4 = int.Parse(物品QualityText.text);
		int num5 = int.Parse(物品LevelText.text);
		string text = 物品词条Text.text;
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity) || num2 <= 0 || num3 <= 0)
		{
			return;
		}
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(",");
			foreach (string text2 in array)
			{
				WordEntryItem wordEntryItem = new WordEntryItem();
				wordEntryItem.id = int.Parse(text2.Split("|")[0]);
				wordEntryItem.wvalue = int.Parse(text2.Split("|")[1]);
				list.Add(wordEntryItem);
			}
		}
		for (int j = 0; j < num3; j++)
		{
			int quality = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(num2).quality);
			int level = -1;
			if (num4 != 0)
			{
				quality = num4;
			}
			if (num5 != 0)
			{
				level = num5;
			}
			Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(num2, 1, mbPopMsgBox: true, 0, quality);
			if (item != null)
			{
				item.CreateData(quality, level);
				if (list.Count > 0)
				{
					item.m_WordEntryList.Clear();
				}
				item.m_WordEntryList.AddRange(list);
			}
		}
	}

	private void BatchCreateItemOneByOne()
	{
		int num = int.Parse(m_BatchCreateItemStartItemId.text);
		int num2 = int.Parse(m_BatchCreateItemEndItemId.text);
		int num3 = int.Parse(m_BatchCreateItemNum.text);
		if (num <= 0 || num2 <= 0 || num3 <= 0 || num > num2)
		{
			return;
		}
		int num4 = num;
		while (num4 <= num2)
		{
			if (ItemPrototype.GetItemPrototype(num4) == null)
			{
				num4++;
				continue;
			}
			for (int i = 0; i < num3; i++)
			{
				int probabilityById = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(num4).quality);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num4, 1, mbPopMsgBox: true, 0, probabilityById)?.CreateData(probabilityById);
			}
			num4++;
		}
	}

	private void BatchCreateItemOneTime()
	{
		int num = int.Parse(m_BatchCreateItemStartItemId.text);
		int num2 = int.Parse(m_BatchCreateItemEndItemId.text);
		int num3 = int.Parse(m_BatchCreateItemNum.text);
		if (num <= 0 || num2 <= 0 || num3 <= 0 || num > num2)
		{
			return;
		}
		int num4 = num;
		while (num4 <= num2)
		{
			if (ItemPrototype.GetItemPrototype(num4) == null)
			{
				num4++;
				continue;
			}
			int probabilityById = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(num4).quality);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num4, num3, mbPopMsgBox: true, 0, probabilityById)?.CreateData(probabilityById);
			num4++;
		}
	}

	private void ShuLiangZhengJia()
	{
		int num = 0;
		int num2 = 9;
		num = 18544;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
		num = 18545;
		item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
	}

	private void WuXiaoHao()
	{
		int num = 0;
		int num2 = 9;
		num = 18546;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
		num = 18547;
		item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
	}

	private void TeShuCiTiao()
	{
		int num = 18540;
		int num2 = 10;
		num = 18542;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
			item.CreateData();
		}
		num = 18543;
		item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
	}

	private void ShuZhiFuDong()
	{
		int num = 18540;
		int num2 = 10;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
		num = 18541;
		item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num, num2);
		if (item != null)
		{
			item.CreateData();
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning($"物品ID：{num}添加{num2}个成功");
			}
		}
	}

	private void SuoYouHeChengWu()
	{
		foreach (KeyValuePair<int, AssemblyData> mTemplate in LivingAssemblyConfig.mTemplateList)
		{
			AssemblyData value = mTemplate.Value;
			WorldManager.Instance.m_PlayerEntity.LearnPeifang(value.recipeId);
			Singleton<ShopStoreSystem>.Instance.ModPlayerMoney(value.money * 10);
			foreach (KeyValuePair<long, int> element in value.elements)
			{
				if (ItemPrototype.mTemplateList[element.Key] == null)
				{
					return;
				}
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(element.Key, element.Value * 10)?.CreateData();
			}
		}
	}

	private void BuFenWuPing()
	{
		int[] array = new int[36]
		{
			9001, 9002, 9003, 29008, 29009, 50001, 50002, 57006, 57007, 46002,
			46003, 45008, 45009, 49007, 49008, 49011, 49012, 49022, 49023, 18017,
			18018, 18019, 18020, 18021, 18022, 18023, 18024, 21001, 21002, 54001,
			54002, 54003, 54005, 54006, 54007, 54008
		};
		for (int i = 0; i < array.Length; i++)
		{
			int probabilityById = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(array[i]).quality);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(array[i], UnityEngine.Random.Range(1, 5), mbPopMsgBox: true, 0, probabilityById)?.CreateData(probabilityById);
		}
	}

	private void FeiGeHaoYouAdd()
	{
		int num = int.Parse(飞鸽好友GUIDText.text);
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMailRole(num);
	}

	private void ChuanSongZuoBiao()
	{
		float x = float.Parse(X.text);
		float y = float.Parse(Y.text);
		float z = float.Parse(Z.text);
		PlayerController.Instance.TransportSafePos(new Vector3(x, y, z));
		if (Debuger.EnableLog)
		{
			Debuger.Log("传送 ： " + x + " " + y + " " + z);
		}
	}

	private void ChuanSongNpc()
	{
		int num = int.Parse(NpcIdInput.text);
		if (num <= 0)
		{
			return;
		}
		if (NpcPrototype.mTemplateList.ContainsKey(num))
		{
			float x = NpcPrototype.mTemplateList[num].x;
			float y = NpcPrototype.mTemplateList[num].y;
			float z = NpcPrototype.mTemplateList[num].z;
			if (WorldManager.Instance.GetController(num) != null)
			{
				x = WorldManager.Instance.GetController(num).Position.x;
				y = WorldManager.Instance.GetController(num).Position.y;
				z = WorldManager.Instance.GetController(num).Position.z;
			}
			PlayerController.Instance.transform.position = new Vector3(x, y, z);
			X.text = x.ToString();
			Y.text = y.ToString();
			Z.text = z.ToString();
		}
		else if (WorldManager.Instance != null && WorldManager.Instance.GetEntityDir() != null && WorldManager.Instance.GetEntityDir().Count > 0 && WorldManager.Instance.HasEntity(num))
		{
			UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(num);
			float x = unitEntity.savePos.x;
			float y = unitEntity.savePos.y;
			float z = unitEntity.savePos.z;
			if (WorldManager.Instance.GetController(num) != null)
			{
				x = WorldManager.Instance.GetController(num).Position.x;
				y = WorldManager.Instance.GetController(num).Position.y;
				z = WorldManager.Instance.GetController(num).Position.z;
			}
			PlayerController.Instance.TransportSafePos(new Vector3(x, y, z));
			X.text = x.ToString();
			Y.text = y.ToString();
			Z.text = z.ToString();
		}
	}

	private void XiuGaiShuXing()
	{
		int num = int.Parse(属性Input.text);
		int num2 = int.Parse(值Input.text);
		switch ((AttriType)num)
		{
		case AttriType.FieldHp:
			WorldManager.Instance.m_PlayerEntity.OnHPChanged(num2);
			break;
		case AttriType.FieldMp:
			WorldManager.Instance.m_PlayerEntity.OnMPChanged(num2);
			break;
		case AttriType.FieldJingLi:
			WorldManager.Instance.m_PlayerEntity.m_UnitController.OnVigorChanged(num2);
			break;
		case AttriType.FieldQingGong:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField((AttriType)num, num2);
			break;
		default:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)num, num2);
			break;
		}
	}

	public override FormType GetFormType()
	{
		return FormType.GMView;
	}

	private void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
	}
}
