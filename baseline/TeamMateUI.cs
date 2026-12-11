using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeamMateUI : MonoBehaviour
{
	public TextMeshProUGUI mateName;

	public Image hp;

	public Image mp;

	public Image icon;

	public BuffContainer buffContainer;

	private long npcId;

	private NpcEntity npc;

	public void Init(long npcId)
	{
		this.npcId = npcId;
		npc = WorldManager.Instance.GetEntity(npcId, mbFromUI: true) as NpcEntity;
		if (npc != null)
		{
			mateName.SetLocalText(npc.GetNpcName());
			if (icon != null)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npc.GetHeadIcon().ToString());
			}
		}
	}

	private void Update()
	{
		if (npc != null)
		{
			int attriResult = npc.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			int attriResult2 = npc.m_AttriManager.GetAttriResult(AttriType.HpMax);
			int attriResult3 = npc.m_AttriManager.GetAttriResult(AttriType.FieldMp);
			int attriResult4 = npc.m_AttriManager.GetAttriResult(AttriType.MpMax);
			hp.fillAmount = (float)attriResult / (float)attriResult2;
			mp.fillAmount = (float)attriResult3 / (float)attriResult4;
		}
	}
}
