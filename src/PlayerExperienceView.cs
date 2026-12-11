using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExperienceView : SelectablePanelHolder
{
	[SerializeField]
	private ExperienceMapNew experienceMap;

	public TextMeshProUGUI txt_Title;

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingLi);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.JingLi);
	}

	private new void Awake()
	{
		base.Awake();
		Button[] componentsInChildren = base.transform.GetComponentsInChildren<Button>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].onClick.AddListener(OnClickBtnDianJi);
		}
	}

	public void OnOpen()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingLi);
		AudioController.PlayBtn("system_guanxi");
		base.gameObject.SetActivate(active: true);
		if (LearnViewNew.Instance.isShowNpc)
		{
			experienceMap.InitExperienceMap(LearnViewNew.Instance.npcEntity.guid, isFromRole: true, needInit: true);
			txt_Title.SetLocalText(LocalString.experience, LearnViewNew.Instance.npcEntity.GetNpcName());
		}
		else
		{
			experienceMap.InitExperienceMap(WorldManager.Instance.m_PlayerEntity.guid, isFromRole: true, needInit: true);
			txt_Title.SetLocalText(LocalString.myexperience);
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		CheckSelectablePanel();
	}

	private void OnClickBtnDianJi()
	{
		AudioController.PlayBtn("system_guanxidian");
	}

	public void OnClose()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		base.gameObject.SetActivate(active: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (this == null)
		{
			return true;
		}
		if (args.Type == MPETypes.Switch_Teammate)
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				experienceMap.InitExperienceMap(LearnViewNew.Instance.npcEntity.guid, isFromRole: true, needInit: true);
				txt_Title.SetLocalText(LocalString.experience, LearnViewNew.Instance.npcEntity.GetNpcName());
			}
			else
			{
				experienceMap.InitExperienceMap(WorldManager.Instance.m_PlayerEntity.guid, isFromRole: true, needInit: true);
				txt_Title.SetLocalText(LocalString.myexperience);
			}
		}
		return true;
	}
}
