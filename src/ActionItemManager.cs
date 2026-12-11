using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ActionItemManager : Form
{
	private static ActionItemManager instance;

	public Button btn_Action;

	public Button btn_Close;

	private float clickTime;

	private bool onClickAndAddTime;

	private GameObject prefab_HuayuanWan;

	private GameObject go_HuayuanWan;

	public float speed;

	public long itemId;

	private List<long> npcIdList = new List<long>();

	public static ActionItemManager Instance => instance;

	private new void Awake()
	{
		instance = this;
		prefab_HuayuanWan = Resources.Load("Prefab/HuayuanWan") as GameObject;
		btn_Action.SetActivate(active: false);
		btn_Close.onClick.AddListener(OnCloseBtnClick);
		npcIdList.Clear();
	}

	public void OnItemAction(ItemActionType type, long itemid)
	{
		itemId = itemid;
		npcIdList.Clear();
		WorldManager.Instance.m_PlayerEntity.m_ItemActionType = type;
		PlayerController.Instance.m_AllowPlayerAction = false;
		switch (type)
		{
		case ItemActionType.HuaYuan:
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("ketou1", "ketou2", 0.5f);
			btn_Action.SetActivate(active: true);
			btn_Action.onClick.RemoveAllListeners();
			btn_Action.onClick.AddListener(OnHuaYuanClick);
			CreateHuaYuanWan();
			List<long> npcId = GetNpcId();
			for (int i = 0; i < npcId.Count; i++)
			{
				WayPointEventManager.Instance.Remove(npcId[i]);
				WayPointEventManager.Instance.OnFinishWayPiont(npcId[i]);
			}
			break;
		}
		case ItemActionType.Music:
			PlayerController.Instance.m_AnimationComponent.PlayAnim("zhujuedazuo");
			break;
		case ItemActionType.None:
			break;
		}
	}

	private List<long> GetNpcId()
	{
		List<long> list = new List<long>();
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (!(dir == null))
			{
				NpcController npcController = dir as NpcController;
				if (!(npcController == null) && npcController.m_Entity != null && npcController.m_Entity.IsRandomNpc() && !npcController.m_Entity.m_CompareWithPlayer && npcController.m_MeshComponent.IsLoadComplete() && npcController.m_MeshComponent.m_MeshObject.activeInHierarchy && !(npcController.DisToPlayer > 15f))
				{
					list.Add(npcController.guid);
				}
			}
		}
		return list;
	}

	public void AddNpcId(long guid)
	{
		if (!npcIdList.Contains(guid))
		{
			npcIdList.Add(guid);
		}
	}

	private new void Update()
	{
		if (onClickAndAddTime)
		{
			if (clickTime < 0.66f)
			{
				clickTime += Time.deltaTime;
				return;
			}
			onClickAndAddTime = false;
			speed = 0f;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ketou2");
		}
	}

	private void CreateHuaYuanWan()
	{
		if (prefab_HuayuanWan == null)
		{
			prefab_HuayuanWan = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/HuayuanWan.FBX");
		}
		if (prefab_HuayuanWan != null)
		{
			if (go_HuayuanWan == null)
			{
				go_HuayuanWan = Object.Instantiate(prefab_HuayuanWan);
			}
			go_HuayuanWan.SetActivate(active: true);
			go_HuayuanWan.transform.position = PlayerController.Instance.transform.position + PlayerController.Instance.transform.forward * 0.5f;
		}
	}

	private void OnHuaYuanClick()
	{
		WorldManager.Instance.m_PlayerEntity.m_KetouCount++;
		if (clickTime == 0f || clickTime >= 0.66f)
		{
			clickTime = 0.66f;
		}
		speed = 0.66f / clickTime;
		onClickAndAddTime = true;
		clickTime = 0f;
		if (PlayerController.Instance.m_AnimationComponent.IsAnimName("idle") || PlayerController.Instance.m_AnimationComponent.IsAnimName("ketou2") || PlayerController.Instance.m_AnimationComponent.IsFinishedCurAnim())
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ketou3", 0f, 0f, speed);
		}
	}

	public void OnCloseBtnClick()
	{
		if (go_HuayuanWan != null)
		{
			go_HuayuanWan.SetActivate(active: false);
		}
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("ketou4", "idle", 0.5f);
		PlayerController.Instance.m_AllowPlayerAction = true;
		switch (WorldManager.Instance.m_PlayerEntity.m_ItemActionType)
		{
		case ItemActionType.HuaYuan:
			WayPointEventManager.Instance.RemoveByWayPointEventType(WayPointEventType.WPET_PlayerHuaYuan);
			break;
		case ItemActionType.Music:
			WayPointEventManager.Instance.RemoveByWayPointEventType(WayPointEventType.WPET_PlayerMusic);
			break;
		}
		itemId = 0L;
		WorldManager.Instance.m_PlayerEntity.m_ItemActionType = ItemActionType.None;
		npcIdList.Clear();
		Close();
	}
}
