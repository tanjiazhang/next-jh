using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class TuJianEnhanceItemSlot : EnhanceItemSlot
{
	public JiangHuView jiangHuView;

	public TuJianEnhanceItemData itemData;

	public RawImage unitImage;

	public Text nameText;

	public Text haoganText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<TuJianEnhanceItemData>();
		if (itemData == null)
		{
			return;
		}
		if (nameText != null)
		{
			nameText.text = itemData.name;
		}
		if (unitImage != null)
		{
			int modelId = 0;
			if (itemData.guid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				modelId = 0;
			}
			else if (WorldManager.Instance.GetEntity(itemData.guid) is NpcEntity { m_NpcPrototypeBase: not null } npcEntity)
			{
				modelId = npcEntity.m_NpcPrototypeBase.modelid;
			}
			if (jiangHuView != null)
			{
				RTTManager.Instance.DrawImage(jiangHuView, unitImage, modelId, nIndex);
			}
		}
		if (haoganText != null)
		{
			int goodwill = itemData.goodwill;
			string haogandu = LocalString.haogandu3;
			haogandu = ((goodwill <= -100) ? (haogandu + LocalString.enemy_1) : ((goodwill <= -90) ? (haogandu + LocalString.enemy_2) : ((goodwill <= -80) ? (haogandu + LocalString.haogandes_5) : ((goodwill <= -70) ? (haogandu + LocalString.enemy_4) : ((goodwill <= -60) ? (haogandu + LocalString.haogandes_4) : ((goodwill <= -50) ? (haogandu + LocalString.enemy_6) : ((goodwill <= -40) ? (haogandu + LocalString.enemy_7) : ((goodwill <= -30) ? (haogandu + LocalString.enemy_8) : ((goodwill <= -20) ? (haogandu + LocalString.enemy_9) : ((goodwill <= -10) ? (haogandu + LocalString.enemy_10) : ((goodwill < 10) ? (haogandu + LocalString.enemy_11) : ((goodwill < 20) ? (haogandu + LocalString.enemy_12) : ((goodwill < 30) ? (haogandu + LocalString.enemy_13) : ((goodwill < 40) ? (haogandu + LocalString.enemy_14) : ((goodwill < 50) ? (haogandu + LocalString.enemy_15) : ((goodwill < 60) ? (haogandu + LocalString.enemy_16) : ((goodwill < 70) ? (haogandu + LocalString.enemy_17) : ((goodwill < 80) ? (haogandu + LocalString.enemy_18) : ((goodwill < 90) ? (haogandu + LocalString.haogandes_8) : ((goodwill >= 100) ? (haogandu + LocalString.enemy_21) : (haogandu + LocalString.enemy_20)))))))))))))))))))));
			haoganText.text = haogandu;
		}
	}

	public override void SetSelectState(bool isCenter)
	{
		base.SetSelectState(isCenter);
		if (unitImage != null)
		{
			unitImage.color = (isCenter ? Color.white : Color.gray);
		}
	}
}
