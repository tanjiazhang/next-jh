using TMPro;
using UnityEngine;

public class RelationLine : MonoBehaviour
{
	public Transform tagTrans;

	public Transform initPos;

	public RelationRole rolePrefab;

	public TextMeshProUGUI txt_Relation;

	public DirectionType LineType { get; set; }

	public RelationLine NextLine { get; set; }

	public RELATION_TYPE RelationType { get; set; }

	public RelationRole CurrentRole { get; set; }

	public int LineIndex { get; set; }

	public void SetLinePositionAndRotation(DirectionType lType, Vector3 initPos)
	{
		LineType = lType;
		Vector3 euler = Vector3.zero;
		Vector3 euler2 = Vector3.zero;
		switch (LineType)
		{
		case DirectionType.Down:
			euler = new Vector3(0f, 0f, 180f);
			euler2 = new Vector3(0f, 0f, 180f);
			break;
		case DirectionType.Left:
			euler = new Vector3(0f, 0f, 90f);
			euler2 = new Vector3(0f, 0f, -90f);
			break;
		case DirectionType.Right:
			euler = new Vector3(0f, 0f, -90f);
			euler2 = new Vector3(0f, 0f, 90f);
			break;
		}
		base.transform.SetPositionAndRotation(initPos, Quaternion.Euler(euler));
		tagTrans.localRotation = Quaternion.Euler(euler2);
	}

	private void SetRoleUIType(RelationRole role, int npcID, RELATION_TYPE rType)
	{
		switch (LineType)
		{
		case DirectionType.Up:
			switch (rType)
			{
			case RELATION_TYPE.RT_FATHER:
				role.SetRoleUIPosAndRotation(DirectionType.Left, initPos.position, npcID, rType);
				break;
			case RELATION_TYPE.RT_MOTHER:
				role.SetRoleUIPosAndRotation(DirectionType.Right, initPos.position, npcID, rType);
				break;
			case RELATION_TYPE.RT_SHIFU:
				role.SetRoleUIPosAndRotation(DirectionType.Left, initPos.position, npcID, rType);
				break;
			case RELATION_TYPE.RT_SON:
			case RELATION_TYPE.RT_DAUGHTER:
				break;
			}
			break;
		case DirectionType.Left:
		case DirectionType.Right:
			if ((uint)(rType - 2) <= 1u || (uint)(rType - 5) <= 4u)
			{
				if (LineIndex % 2 == 0)
				{
					role.SetRoleUIPosAndRotation(DirectionType.Down, initPos.position, npcID, rType);
				}
				else
				{
					role.SetRoleUIPosAndRotation(DirectionType.Up, initPos.position, npcID, rType);
				}
				if ((rType == RELATION_TYPE.RT_TUDI || rType == RELATION_TYPE.RT_FRIEND || rType == RELATION_TYPE.RT_ENEMY) && LineIndex == 0)
				{
					tagTrans.gameObject.SetActive(value: true);
					txt_Relation.SetLocalText(LocalStringArray.relationNames[(int)rType]);
				}
			}
			break;
		case DirectionType.None:
		case DirectionType.Down:
			break;
		}
	}

	public RelationRole InitRole(int npcID, RELATION_TYPE rType)
	{
		RelationRole relationRole = Object.Instantiate(rolePrefab, base.transform);
		SetRoleUIType(relationRole, npcID, rType);
		CurrentRole = relationRole;
		return relationRole;
	}

	public float GetWidth()
	{
		return GetComponent<RectTransform>().rect.width;
	}

	public float GetHeight()
	{
		return GetComponent<RectTransform>().rect.height;
	}
}
