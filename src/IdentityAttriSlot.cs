using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class IdentityAttriSlot : UIItemSlot
{
	public IdentityAttriInfo data;

	public TextMeshProUGUI txt_AttriName;

	public TextMeshProUGUI txt_AttriValue;

	public Image img_Fill;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<IdentityAttriInfo>();
		if (data != null)
		{
			InitSlot(data.attriType);
		}
	}

	public void InitSlot(int attriId)
	{
		AttriManager attriManager = WorldManager.Instance.m_PlayerEntity.m_AttriManager;
		txt_AttriName.SetLocalText(LocalStringArray.m_AttrName[attriId]);
		int attriResult = attriManager.GetAttriResult((AttriType)attriId);
		int num = Tools.LVL_GRADE[Tools.LVL_GRADE.Length - 1];
		txt_AttriValue.SetLocalText($"{attriResult}/{num}");
		img_Fill.fillAmount = 1f * (float)attriResult / (float)num;
		base.gameObject.SetActivate(active: true);
	}
}
