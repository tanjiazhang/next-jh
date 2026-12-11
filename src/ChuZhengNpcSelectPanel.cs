using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengNpcSelectPanel : MonoBehaviour
{
	[SerializeField]
	private ChuZhengNpcSelectAdapter adapter;

	[SerializeField]
	private Button btn_OK;

	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private Sprite[] sp_Realms;

	[SerializeField]
	private Sprite[] sp_Titles;

	private MenPaiChuZhengPanel BasePanel;

	private ChuZhengNpcType m_Type;

	private long m_NpcId;

	public long SelectNpcId { get; private set; }

	private void Awake()
	{
		btn_OK.onClick.AddListener(OnButtonOKClick);
		btn_Back.onClick.AddListener(OnButtonBackClick);
	}

	public void OpenPanel(ChuZhengNpcType type, long selectNpcId = 0L)
	{
		base.gameObject.SetActivate(active: true);
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiChuZhengPanel>();
		}
		m_Type = type;
		long npcId = (SelectNpcId = selectNpcId);
		m_NpcId = npcId;
		List<long> allNpc = BasePanel.GetAllNpc();
		List<ChuZhengNpcSelectAdapterModle> list = new List<ChuZhengNpcSelectAdapterModle>();
		foreach (long item in allNpc)
		{
			list.Add(new ChuZhengNpcSelectAdapterModle(item));
		}
		adapter.SetItems(list);
		if (selectNpcId > 0)
		{
			adapter.AutoSelectFirst();
		}
	}

	public void ClosePanel(bool byEsc = false)
	{
		base.gameObject.SetActivate(active: false);
		if (byEsc)
		{
			BasePanel.OnChuZhengNpcSelect(m_NpcId);
		}
	}

	private void OnButtonOKClick()
	{
		ClosePanel();
		BasePanel.OnChuZhengNpcSelect(SelectNpcId);
	}

	private void OnButtonBackClick()
	{
		ClosePanel();
		BasePanel.OnChuZhengNpcSelect(m_NpcId);
	}

	public Sprite GetRealmSprite(int realmLevel)
	{
		return sp_Realms[realmLevel];
	}

	public Sprite GetTitleSprite()
	{
		return sp_Titles[(m_Type == ChuZhengNpcType.主将) ? 1u : 0u];
	}

	public void OnNpcItemSelect(long npcId)
	{
		if (SelectNpcId == npcId)
		{
			SelectNpcId = 0L;
		}
		else
		{
			SelectNpcId = npcId;
		}
		adapter.RefreshAllVH();
	}
}
