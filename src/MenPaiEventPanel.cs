using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiEventPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private MenPaiEventListAdapter m_Adapter;

	private MenPaiView BaseView;

	private void Awake()
	{
		btn_Back.onClick.AddListener(ClosePanel);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		List<MenPaiEventListAdapterModle> list = MenPaiView.MenPaiEntity.QuestManager.m_ExperienceList.Select((MenPaiQuest e) => new MenPaiEventListAdapterModle
		{
			data = e
		}).ToList();
		list.Reverse();
		if (list.Count > 0)
		{
			m_Adapter.SetItems(list);
			m_Adapter.AutoSelectFirst();
		}
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}
}
