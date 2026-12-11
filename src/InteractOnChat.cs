using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class InteractOnChat : MonoSingleton<InteractOnChat>
{
	public NpcInteractButtonSlot[] btns_Interact;

	public Button btn_Up;

	public Button btn_Down;

	public CanvasGroup cg_Tip;

	public InteractOther otherInteract;

	private List<NpcInteract> _interacts = new List<NpcInteract>();

	private int[] dataOnShow;

	private bool canScroll;

	[HideInInspector]
	public NpcController npc;

	public Sprite[] spt_bg = new Sprite[2];

	private void Start()
	{
		btn_Up?.onClick.AddListener(OnUpButtonClick);
		btn_Down?.onClick.AddListener(OnDownButtonClick);
	}

	private void Update()
	{
		if (!canScroll)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis >= 0.1f)
		{
			UpAward();
			if (cg_Tip.alpha >= 1f)
			{
				StartCoroutine(HideTip());
			}
		}
		else if (axis <= -0.1f)
		{
			DownAward();
			if (cg_Tip.alpha >= 1f)
			{
				StartCoroutine(HideTip());
			}
		}
	}

	public void InitData(int npcid)
	{
		base.gameObject.SetActive(value: true);
		npc = WorldManager.Instance.GetNpc(npcid);
		_interacts = new List<NpcInteract>();
		if (npc.m_Entity.m_Revenge)
		{
			_interacts.Add(new NpcInteract());
			_interacts.Add(new NpcInteract());
			_interacts[0].type = NpcInteract.INTERACT_TYPE.IT_KILLHIM;
			_interacts[1].type = NpcInteract.INTERACT_TYPE.IT_GIVEUPHIM;
		}
		else if (npc.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && npc.m_Entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Jail)
		{
			List<NpcInteract.INTERACT_TYPE> list = new List<NpcInteract.INTERACT_TYPE>
			{
				NpcInteract.INTERACT_TYPE.IT_LetOff,
				NpcInteract.INTERACT_TYPE.IT_Torture,
				NpcInteract.INTERACT_TYPE.IT_XiuRu,
				NpcInteract.INTERACT_TYPE.IT_KongHe,
				NpcInteract.INTERACT_TYPE.IT_LeSuo
			};
			for (int i = 0; i < list.Count; i++)
			{
				_interacts.Add(new NpcInteract());
				_interacts[i].type = list[i];
			}
		}
		else
		{
			NpcInteract npcInteract = new NpcInteract();
			npcInteract.type = NpcInteract.INTERACT_TYPE.IT_TALK;
			_interacts.Add(npcInteract);
			if (RelationShipManager.Instance.HasNpcXianLiaoGuo(npcid))
			{
				List<NpcInteract> npcInteractsByNpcID = NpcInteract.GetNpcInteractsByNpcID(npc.m_Entity.guid);
				NpcPrototype npcPrototype = (WorldManager.Instance.GetUnit(npcid) as NpcController).m_Entity.m_NpcPrototype;
				NpcInteract.INTERACT_TYPE ty = NpcInteract.INTERACT_TYPE.IT_INTERACT;
				NpcPrototype.NPC_SUB_TYPE npcSubType = npcPrototype.NpcSubType;
				if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
				{
					NpcInteract npcInteract2 = new NpcInteract();
					npcInteract2.type = NpcInteract.INTERACT_TYPE.IT_INTERACT;
					_interacts.Add(npcInteract2);
				}
				else if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
				{
					_interacts.Add(new NpcInteract
					{
						type = NpcInteract.INTERACT_TYPE.IT_INTERACT
					});
					NpcInteract npcInteract3 = npcInteractsByNpcID.Find((NpcInteract value) => value.type == NpcInteract.INTERACT_TYPE.IT_TELEPORT);
					if (npcInteract3 == null)
					{
						_interacts.Add(new NpcInteract
						{
							type = NpcInteract.INTERACT_TYPE.IT_TELEPORT
						});
					}
					else if (npcInteract3 != null && npcInteract3.condition != null && AnswerViewNew.IsMatchAnswerExtraConditions(npcInteract3.condition))
					{
						_interacts.Add(new NpcInteract
						{
							type = NpcInteract.INTERACT_TYPE.IT_TELEPORT
						});
					}
				}
				else
				{
					while (ty <= NpcInteract.INTERACT_TYPE.IT_PRESENT)
					{
						NpcInteract.INTERACT_TYPE iNTERACT_TYPE;
						if (ty == NpcInteract.INTERACT_TYPE.IT_TALK)
						{
							iNTERACT_TYPE = ty + 1;
							ty = iNTERACT_TYPE;
							continue;
						}
						if (ty == NpcInteract.INTERACT_TYPE.IT_JIEYUAN)
						{
							int sex = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.sex;
							int num = npc.m_Entity.NpcGender();
							if ((sex | num) != 12)
							{
								iNTERACT_TYPE = ty + 1;
								ty = iNTERACT_TYPE;
								continue;
							}
						}
						if (ty == NpcInteract.INTERACT_TYPE.IT_JIEYI)
						{
							int sex2 = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.sex;
							int num2 = npc.m_Entity.NpcGender();
							if ((sex2 | num2) == 12)
							{
								iNTERACT_TYPE = ty + 1;
								ty = iNTERACT_TYPE;
								continue;
							}
						}
						NpcInteract npcInteract4 = npcInteractsByNpcID.Find((NpcInteract value) => value.type == ty);
						if (npcInteract4 != null)
						{
							if (npcInteract4.condition2 != null && AnswerViewNew.IsMatchAnswerExtraConditions(npcInteract4.condition2))
							{
								iNTERACT_TYPE = ty + 1;
								ty = iNTERACT_TYPE;
								continue;
							}
							if (npcInteract4.condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(npcInteract4.condition))
							{
								iNTERACT_TYPE = ty + 1;
								ty = iNTERACT_TYPE;
								continue;
							}
						}
						NpcInteract npcInteract5 = new NpcInteract();
						npcInteract5.type = npcInteract4?.type ?? ty;
						npcInteract5.paramString = ((npcInteract4 == null) ? "0" : npcInteract4.paramString);
						if (RelationShipManager.Instance.IsReachNpcHaoGan(npcid, npcInteract5))
						{
							_interacts.Add(npcInteract5);
						}
						iNTERACT_TYPE = ty + 1;
						ty = iNTERACT_TYPE;
					}
				}
				for (int num3 = 0; num3 < npcInteractsByNpcID.Count; num3++)
				{
					NpcInteract.INTERACT_TYPE type = npcInteractsByNpcID[num3].type;
					switch (type)
					{
					case NpcInteract.INTERACT_TYPE.IT_MENPAIJIARU:
					{
						int sectid = npc.m_Entity.sectid;
						if (sectid > 0 && Singleton<SectSystem>.Instance.GetEntitySectID(PlayerController.Instance.guid) == sectid)
						{
							continue;
						}
						break;
					}
					case NpcInteract.INTERACT_TYPE.IT_SHOP:
					case NpcInteract.INTERACT_TYPE.IT_PK:
					case NpcInteract.INTERACT_TYPE.IT_SCRIPT:
					case NpcInteract.INTERACT_TYPE.IT_ELIXIR:
					case NpcInteract.INTERACT_TYPE.IT_SMELT:
					case NpcInteract.INTERACT_TYPE.IT_DAB:
					case NpcInteract.INTERACT_TYPE.IT_SEW:
					case NpcInteract.INTERACT_TYPE.IT_WINE:
					case NpcInteract.INTERACT_TYPE.IT_COOK:
					case NpcInteract.INTERACT_TYPE.IT_CONSULT:
					case NpcInteract.INTERACT_TYPE.IT_COMPARE:
					case NpcInteract.INTERACT_TYPE.IT_PREACH:
					case NpcInteract.INTERACT_TYPE.IT_WASH:
					case NpcInteract.INTERACT_TYPE.IT_INTENSIFY:
					case NpcInteract.INTERACT_TYPE.IT_ENTRUST:
					case NpcInteract.INTERACT_TYPE.IT_MENPAISHANGDIAN:
					case NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG:
					case NpcInteract.INTERACT_TYPE.IT_MENPAICHUANGONG:
					case NpcInteract.INTERACT_TYPE.IT_MENPAITUICHU:
					case NpcInteract.INTERACT_TYPE.IT_JINGYUZHU:
					case NpcInteract.INTERACT_TYPE.IT_ZHENGDUOLEI:
					case NpcInteract.INTERACT_TYPE.IT_PAIMAIHANG:
					case NpcInteract.INTERACT_TYPE.IT_XUANSHANG_FUZEREN:
						break;
					default:
						continue;
					}
					if (type == NpcInteract.INTERACT_TYPE.IT_MENPAITUICHU)
					{
						int sectid2 = npc.m_Entity.sectid;
						if (sectid2 > 0 && Singleton<SectSystem>.Instance.GetEntitySectID(PlayerController.Instance.guid) != sectid2)
						{
							continue;
						}
					}
					if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
					{
						int sectid3 = npc.m_Entity.sectid;
						if (type == NpcInteract.INTERACT_TYPE.IT_SHOP && Singleton<SectSystem>.Instance.GetSectHaoganToPlayer(sectid3) < 25)
						{
							continue;
						}
					}
					else if (type != NpcInteract.INTERACT_TYPE.IT_ENTRUST && !RelationShipManager.Instance.IsReachNpcHaoGan(npcid, npcInteractsByNpcID[num3]))
					{
						continue;
					}
					if ((npcInteractsByNpcID[num3].condition2 == null || !AnswerViewNew.IsMatchAnswerExtraConditions(npcInteractsByNpcID[num3].condition2)) && (npcInteractsByNpcID[num3].condition == null || AnswerViewNew.IsMatchAnswerExtraConditions(npcInteractsByNpcID[num3].condition)))
					{
						_interacts.Add(npcInteractsByNpcID[num3]);
					}
				}
				if (npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
				{
					NpcInteract npcInteract6 = new NpcInteract();
					npcInteract6.type = NpcInteract.INTERACT_TYPE.IT_TATAKAIYI;
					_interacts.Add(npcInteract6);
				}
				if (npc.m_Entity.IsRandomNpc() && npc.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
				{
					NpcInteract npcInteract7 = new NpcInteract();
					npcInteract7.type = NpcInteract.INTERACT_TYPE.IT_ROB;
					_interacts.Add(npcInteract7);
				}
				if (npc.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT && RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, npcid) >= 50 && RelationShipManager.Instance.GetQingFenValue(npcid) >= 1000)
				{
					NpcInteract npcInteract8 = new NpcInteract();
					npcInteract8.type = NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO;
					_interacts.Add(npcInteract8);
				}
			}
		}
		canScroll = _interacts.Count >= btns_Interact.Length;
		int num4 = btns_Interact.Length;
		dataOnShow = (canScroll ? new int[btns_Interact.Length] : new int[_interacts.Count]);
		cg_Tip.gameObject.SetActive(canScroll);
		for (int num5 = 0; num5 < num4; num5++)
		{
			if (num5 >= _interacts.Count)
			{
				btns_Interact[num5].SetActivate(active: false);
				continue;
			}
			btns_Interact[num5].SetActivate(active: true);
			dataOnShow[num5] = ((num5 < num4 - 1) ? num5 : (_interacts.Count - 1));
			btns_Interact[num5].ResetData(_interacts[dataOnShow[num5]]);
		}
	}

	public void OnUpButtonClick()
	{
		if (canScroll)
		{
			UpAward();
		}
	}

	public void OnDownButtonClick()
	{
		if (canScroll)
		{
			DownAward();
		}
	}

	private void UpAward()
	{
		for (int i = 0; i < dataOnShow.Length; i++)
		{
			if (++dataOnShow[i] >= _interacts.Count)
			{
				dataOnShow[i] = 0;
			}
			btns_Interact[i].ResetData(_interacts[dataOnShow[i]]);
		}
	}

	private void DownAward()
	{
		for (int i = 0; i < dataOnShow.Length; i++)
		{
			if (--dataOnShow[i] < 0)
			{
				dataOnShow[i] = _interacts.Count - 1;
			}
			btns_Interact[i].ResetData(_interacts[dataOnShow[i]]);
		}
	}

	private IEnumerator HideTip()
	{
		float timer = 0.75f;
		float time = 0.75f;
		while (timer > 0f)
		{
			timer -= Time.deltaTime;
			cg_Tip.alpha = timer / time;
			yield return null;
		}
		cg_Tip.alpha = 0f;
	}
}
