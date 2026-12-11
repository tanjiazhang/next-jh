using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class GmManager
{
	private delegate bool HandlerExeFunc(string[] cmd);

	private static Dictionary<string, HandlerExeFunc> handlerMap = new Dictionary<string, HandlerExeFunc>(500);

	private static bool isInit = false;

	private static void Init()
	{
		if (!isInit)
		{
			isInit = true;
			handlerMap.Add("createentity", CreateEntity);
			handlerMap.Add("createentityplayerpos", CreateEntityPlayerPos);
			handlerMap.Add("reloaddb", ReloadDB);
			handlerMap.Add("learnxinfa", LearnXinfa);
			handlerMap.Add("enterhslj", EnterHSLJ);
			handlerMap.Add("accpetquest", AccpetQuest);
			handlerMap.Add("transport", Transport);
			handlerMap.Add("blocknpc", BlockNpc);
			handlerMap.Add("checkself", CheckSelf);
			handlerMap.Add("depthprepass", DepthPrepass);
			handlerMap.Add("srpbatch", SPRBatch);
			handlerMap.Add("debugnpccnt", DebugNpcCnt);
			handlerMap.Add("testdropgroup", TestDropGroup);
			handlerMap.Add("calcitemmemorysize", CalcItemMemorySize);
			handlerMap.Add("calcuateSpellMangerMemory", CalcuateSpellMangerMemory);
			handlerMap.Add("calcuateRelationShipMemory", CalcuateRelationShipMemory);
			handlerMap.Add("calcuatenpcmgrmemory", CalcuateNpcMgrMemory);
			handlerMap.Add("calcatenpcmemory", CalcateNpcMemory);
			handlerMap.Add("calccsvmemory", CalcCsvMemory);
			handlerMap.Add("calccsvgrowthmemory", calcCsvGrowthMemory);
		}
	}

	public static bool ExecuteCmd(string gmCmd)
	{
		Init();
		string[] array = gmCmd.Split(' ');
		if (array.Length != 0 && handlerMap.TryGetValue(array[0], out var value))
		{
			return value(array);
		}
		return false;
	}

	private static bool CreateEntity(string[] splitCmd)
	{
		int num = int.Parse(splitCmd[1]);
		return WorldManager.Instance.CreateEntityByGM(num);
	}

	private static bool CreateEntityPlayerPos(string[] splitCmd)
	{
		int num = int.Parse(splitCmd[1]);
		int num2 = ((splitCmd.Length != 3) ? 1 : int.Parse(splitCmd[2]));
		NpcPrototype infoById = NpcPrototype.GetInfoById(num, mbShowLog: false);
		if (infoById.characterlineFlag != 0 && (infoById.characterlineFlag & WorldManager.Instance.GetCharacterLine()) == 0)
		{
			return false;
		}
		if (infoById != null)
		{
			for (int i = 0; i < num2; i++)
			{
				UnitEntity unitEntity = null;
				int num3 = RefreshManager.Instance.g_nGuid++;
				WorldManager.Instance.RemoveEntity(num3);
				unitEntity = EntityFactory.CreateEntity(num3, infoById.id);
				if (unitEntity != null)
				{
					Vector3 pos = (unitEntity.savePos = PlayerController.Instance.Position);
					unitEntity.m_bNeedSave = false;
					unitEntity.SetUnitEntityActive(active: true);
					unitEntity.UpdateBlockIndex(pos);
				}
			}
		}
		return true;
	}

	private static bool ReloadDB(string[] splitCmd)
	{
		return false;
	}

	private static bool LearnXinfa(string[] splitCmd)
	{
		int num = int.Parse(splitCmd[1]);
		int num2 = int.Parse(splitCmd[2]);
		UnitEntity entity = WorldManager.Instance.GetEntity(num);
		if (entity == null)
		{
			return false;
		}
		(entity as NpcEntity).m_SpellManager.LearnSpell(num2);
		return true;
	}

	private static bool EnterHSLJ(string[] splitCmd)
	{
		PlayerController.Instance.EnterHSLJ();
		return true;
	}

	private static bool AccpetQuest(string[] splitCmd)
	{
		long id = long.Parse(splitCmd[1]);
		int modId = 0;
		if (splitCmd.Length > 2)
		{
			modId = int.Parse(splitCmd[2]);
		}
		DataMgr.MakeInt64(modId, ref id);
		QuestPrototype infoById = QuestPrototype.GetInfoById(id);
		if (infoById != null)
		{
			if (infoById.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
			{
				WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[0].Clear();
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(id);
		}
		return true;
	}

	private static bool Transport(string[] splitCmd)
	{
		try
		{
			string[] array = splitCmd[1].Split(',');
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			float z = float.Parse(array[2]);
			PlayerController.Instance.transform.SetPositionAndRotation(new Vector3(x, y, z), PlayerController.Instance.transform.rotation);
		}
		catch (Exception)
		{
		}
		return true;
	}

	private static bool BlockNpc(string[] splitCmd)
	{
		try
		{
			int num = int.Parse(splitCmd[1]);
			if (num > 0)
			{
				foreach (long item in WorldManager.Instance.m_Dir.Keys.ToList())
				{
					if (item != 1)
					{
						WorldManager.Instance.RemoveObject(item);
					}
				}
			}
			WorldManager.Instance.m_BlockEntity = num > 0;
		}
		catch (Exception)
		{
		}
		return true;
	}

	private static bool CheckSelf(string[] splitCmd)
	{
		GameObject gameObject = PlayerController.Instance.gameObject;
		List<Material> list = new List<Material>();
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material != null)
				{
					list.Add(material);
				}
			}
		}
		foreach (Material item in list)
		{
			if (item == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("Material 丢失 : " + item.name);
				}
				continue;
			}
			if (item.shader == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("Shader 丢失 : " + item.name);
				}
				continue;
			}
			string[] texturePropertyNames = item.GetTexturePropertyNames();
			foreach (string text in texturePropertyNames)
			{
				if (item.GetTexture(text) == null && text.Contains("unity") && Debuger.EnableLog)
				{
					Debuger.LogError("贴图丢失 : " + text + " " + item.name);
				}
			}
		}
		return true;
	}

	private static bool CalcItemMemorySize(string[] splitCmd)
	{
		WorldManager.Instance.calculateItemMemory();
		return true;
	}

	private static bool CalcuateSpellMangerMemory(string[] splitCmd)
	{
		WorldManager.Instance.calcuateSpellMangerMemory();
		return true;
	}

	private static bool calcCsvGrowthMemory(string[] splitCmd)
	{
		string text = MemoryMeasurementUtility.GenerateReport(MemoryMeasurementUtility.Calculate(GrowManager.Instance));
		Debug.LogFormat("calcCsvGrowthMemory \n" + text);
		text = MemoryMeasurementUtility.GenerateReport(MemoryMeasurementUtility.Calculate(Singleton<VirtualEventManager>.Instance));
		Debug.LogFormat("calcCsvGrowthMemory VirtualEventManager \n" + text);
		return true;
	}

	private static bool CalcCsvMemory(string[] splitCmd)
	{
		Singleton<DataMgr>.Instance.calcCsvMemorySize();
		return true;
	}

	private static bool CalcateNpcMemory(string[] splitCmd)
	{
		WorldManager.Instance.calcNpcMemory();
		return true;
	}

	private static bool CalcuateNpcMgrMemory(string[] splitCmd)
	{
		WorldManager.Instance.calcNpcMgrMemory();
		return true;
	}

	private static bool CalcuateRelationShipMemory(string[] splitCmd)
	{
		string text = MemoryMeasurementUtility.GenerateReport(MemoryMeasurementUtility.Calculate(RelationShipManager.Instance));
		Debug.LogFormat("CalcuateRelationShipMemory \n" + text);
		return true;
	}

	private static bool TestDropGroup(string[] splitCmd)
	{
		try
		{
			int num = int.Parse(splitCmd[1]);
			LootMgr.Instance.LootItemsByModel(num, WorldManager.Instance.m_PlayerEntity.m_Controller.transform.position, 0L, 0L, 0L);
		}
		catch (Exception)
		{
		}
		return true;
	}

	private static bool DebugNpcCnt(string[] gmCmd)
	{
		WorldManager.Instance.LogNpc();
		return true;
	}

	private static bool DepthPrepass(string[] gmCmd)
	{
		return true;
	}

	private static bool SPRBatch(string[] gmCmd)
	{
		return true;
	}
}
