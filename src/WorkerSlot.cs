using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class WorkerSlot : UIItemSlot
{
	public Image bg;

	public Image lightImage;

	public Image icon;

	public TextMeshProUGUI nameText;

	public QingLouView qingLouView;

	private NpcEntity entity;

	private List<string> colorStr = new List<string> { "ffc36b", "eb6868", "83d5e4" };

	protected override void OnReset()
	{
		base.OnReset();
		int index = nIndex / 4;
		bg.sprite = qingLouView.addSprites[index];
		lightImage.sprite = qingLouView.lightSprites[index];
		long npcByJob = Singleton<QingLouManager>.Instance.GetNpcByJob(nIndex);
		bool flag = npcByJob != 0;
		lightImage.SetActivate(flag);
		icon.SetActivate(flag);
		nameText.SetActivate(flag);
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			OnClickItem();
		};
		orAddComponent.On_MouseClick = delegate
		{
			qingLouView.OpenStaffMask(nIndex);
		};
		if (flag)
		{
			entity = WorldManager.Instance.GetEntity(npcByJob, mbFromUI: true) as NpcEntity;
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, entity.GetHeadIcon().ToString());
			nameText.SetLocalText("<color=#" + colorStr[index] + ">" + LocalStringArray.qingloutitles[nIndex] + "</color>" + entity.GetNpcName());
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (Singleton<QingLouManager>.Instance.GetNpcByJob(nIndex) != 0)
		{
			qingLouView.RefreshMidInfo(nIndex);
		}
	}
}
