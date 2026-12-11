using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelationRole : MonoBehaviour
{
	public RectTransform rect;

	public RectTransform lineTrans;

	public RectTransform nameTrans;

	public GameObject deceasedObj;

	public GameObject go_Select;

	public Image portrait;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI relationText;

	private bool dead;

	public Button btn_Introduce;

	public Image[] flls_Haogan;

	public Button btn_Gray;

	public Image img_RoleBg;

	public Image img_RoleNameBg;

	public Sprite[] sp_RoleFrameBg;

	public Sprite[] sp_RoleNameFrameBg;

	[HideInInspector]
	private DirectionType RolePosType { get; set; }

	public RELATION_TYPE RelationType { get; set; }

	public int NpcID { get; set; }

	private void Awake()
	{
		btn_Introduce.onClick.AddListener(delegate
		{
			if (NpcRelationNodeNew.Instance != null)
			{
				NpcRelationNodeNew.Instance.ShowIntroduce(NpcID, dead, RelationType);
				NpcRelationNodeNew.Instance.SetSelected(go_Select);
			}
		});
	}

	public void SetRoleUIPosAndRotation(DirectionType rType, Vector3 targetPosition, int npcId, RELATION_TYPE curType)
	{
		NpcID = npcId;
		RolePosType = rType;
		RelationType = curType;
		Quaternion localRotation = Quaternion.identity;
		Quaternion localRotation2 = Quaternion.identity;
		Vector2 pivot = Vector2.zero;
		float size = 0f;
		switch (RolePosType)
		{
		case DirectionType.Up:
			localRotation = Quaternion.Euler(0f, 0f, 180f);
			localRotation2 = Quaternion.Euler(0f, 0f, 180f);
			pivot = new Vector2(0.5f, 0f);
			size = 240f;
			break;
		case DirectionType.Down:
			localRotation = Quaternion.Euler(0f, 0f, 0f);
			localRotation2 = Quaternion.Euler(0f, 0f, 0f);
			pivot = new Vector2(0.5f, 1f);
			size = 240f;
			break;
		case DirectionType.Left:
			localRotation = Quaternion.Euler(0f, 0f, -90f);
			localRotation2 = Quaternion.Euler(0f, 0f, 90f);
			pivot = new Vector2(1.25f, 0.5f);
			size = 360f;
			break;
		case DirectionType.Right:
			localRotation = Quaternion.Euler(0f, 0f, 90f);
			localRotation2 = Quaternion.Euler(0f, 0f, -90f);
			pivot = new Vector2(-0.25f, 0.5f);
			size = 360f;
			break;
		}
		lineTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		lineTrans.localRotation = localRotation;
		nameTrans.localRotation = localRotation2;
		rect.pivot = pivot;
		base.transform.SetPositionAndRotation(targetPosition, Quaternion.identity);
		relationText.SetLocalText(LocalStringArray.relationNames[(int)curType]);
		RELATION_TYPE relationType = RelationType;
		if (relationType == RELATION_TYPE.RT_TUDI || (uint)(relationType - 8) <= 1u)
		{
			nameTrans.gameObject.SetActive(value: false);
		}
		img_RoleBg.sprite = sp_RoleFrameBg[0];
		img_RoleNameBg.sprite = sp_RoleNameFrameBg[0];
		if (npcId > 0)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
			dead = npcEntity?.m_bDead ?? RelationShip.IsDeadNpc(NpcInteractionViewNew.Instance.NpcEntity.guid, NpcID, RelationType);
			deceasedObj.SetActive(dead);
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (npcId == WorldManager.Instance.m_PlayerEntity.guid)
			{
				empty = WorldManager.Instance.m_PlayerEntity.m_name;
				empty2 = npcId.ToString();
			}
			else
			{
				empty = npcEntity.GetNpcName();
				empty2 = npcEntity.GetHeadIcon().ToString();
			}
			nameText.SetLocalText(empty);
			portrait.sprite = Tools.GetIconSprite(IconType.IT_HEAD, empty2);
			bool flag = WorldManager.Instance.IsPlayer(npcId);
			flls_Haogan[0].transform.parent.transform.parent.gameObject.SetActive(!flag);
			if (!flag)
			{
				int haoganValue = RelationShipManager.Instance.GetHaoganValue(npcId, PlayerController.Instance.guid);
				flls_Haogan[0].transform.parent.transform.parent.gameObject.SetActive(haoganValue != 0);
				if (haoganValue != 0)
				{
					string text = ((haoganValue > 0) ? "hao" : "huai");
					Sprite iconSprite = Tools.GetIconSprite(IconType.IT_ExpSprite, text ?? "");
					haoganValue = Mathf.Abs(haoganValue);
					for (int i = 0; i < flls_Haogan.Length; i++)
					{
						flls_Haogan[i].sprite = iconSprite;
						int num = ((haoganValue > 25) ? 25 : haoganValue);
						flls_Haogan[i].fillAmount = (float)num / 25f;
						haoganValue = Mathf.Clamp(haoganValue - 25, 0, 100);
					}
				}
			}
			btn_Gray.interactable = !dead;
			if (dead)
			{
				img_RoleBg.sprite = sp_RoleFrameBg[1];
				img_RoleNameBg.sprite = sp_RoleNameFrameBg[1];
			}
		}
		else
		{
			long guid = NpcInteractionViewNew.Instance.NpcEntity.guid;
			nameText.SetLocalText(RelationShipManager.Instance.GetRandomRelationShipName(guid, curType));
			portrait.sprite = Tools.GetIconSprite(IconType.IT_HEAD, RelationShipManager.Instance.GetRandomRelationShipHeadIcon(guid, curType));
			flls_Haogan[0].transform.parent.transform.parent.gameObject.SetActive(value: false);
			dead = RelationShipManager.Instance.IsRandomRelationShipNpcDead(guid, curType);
			deceasedObj.SetActive(dead);
			btn_Gray.interactable = !dead;
			if (dead)
			{
				img_RoleBg.sprite = sp_RoleFrameBg[1];
				img_RoleNameBg.sprite = sp_RoleNameFrameBg[1];
			}
		}
	}

	public void SetSelected(bool selected)
	{
		go_Select.SetActive(selected);
	}

	public bool IsDeadNpc()
	{
		bool result = false;
		int keyByNpcid = RelationShip.GetKeyByNpcid(NpcInteractionView.Instance.NpcEntity.guid);
		if (RelationShip.mTemplateList.TryGetValue(keyByNpcid, out var value))
		{
			string[] array = value.rela[(int)RelationType].Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length > 1 && uint.TryParse(array2[0], out var result2) && result2 == NpcID)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
