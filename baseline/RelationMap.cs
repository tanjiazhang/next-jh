using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelationMap : MonoBehaviour
{
	[SerializeField]
	private Image img_Main;

	[SerializeField]
	private TextMeshProUGUI txt_Main;

	[SerializeField]
	private Button btn_Main;

	[SerializeField]
	private GameObject go_Selected;

	[Header("根节点")]
	public Transform content;

	public Transform startPos;

	public ScrollRect scrollRect;

	public RectTransform contentRect;

	public RectTransform viewportRT;

	[Header("模板")]
	public RelationLine linePrefab;

	public RelationRole rolePrefab;

	[Header("缩放")]
	public Button zoomBtn;

	public TextMeshProUGUI zoomText;

	[Header("UI Component")]
	public GameObject npcHeadPrefab;

	[Header("好感")]
	public Image[] flls_Haogan;

	public bool relationMapInitialized;

	private Vector3 _baseZoomScale = Vector3.one;

	private Vector3 _zoomScale;

	private float _zoomFactor;

	private float _contentWidth;

	private float _contentHeight;

	private int _zoomIndex;

	public const float roleUIOffset = 500f;

	private readonly float[] zoomFactors = new float[4] { 0.25f, 0.5f, 0.75f, 1f };

	private Dictionary<RELATION_TYPE, RelationLine> dic = new Dictionary<RELATION_TYPE, RelationLine>();

	private List<RelationLine> noRoleLines = new List<RelationLine>();

	public static readonly RELATION_TYPE[] rTypes = new RELATION_TYPE[11]
	{
		RELATION_TYPE.RT_SHIFU,
		RELATION_TYPE.RT_FATHER,
		RELATION_TYPE.RT_MOTHER,
		RELATION_TYPE.RT_MATE,
		RELATION_TYPE.RT_SON,
		RELATION_TYPE.RT_DAUGHTER,
		RELATION_TYPE.RT_BROTHER,
		RELATION_TYPE.RT_SISTER,
		RELATION_TYPE.RT_TUDI,
		RELATION_TYPE.RT_FRIEND,
		RELATION_TYPE.RT_ENEMY
	};

	private void Awake()
	{
		zoomBtn.onClick.AddListener(ZoomContent);
	}

	public void InitRelationMap(long npcid)
	{
		if (relationMapInitialized)
		{
			return;
		}
		for (int i = 0; i < rTypes.Length; i++)
		{
			RELATION_TYPE rELATION_TYPE = rTypes[i];
			List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(npcid, rELATION_TYPE);
			InitNpcRelationshipMap(relationShipByNpcId, rELATION_TYPE);
		}
		btn_Main.onClick.RemoveAllListeners();
		btn_Main.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_guanxidian");
			SetSelected(go_Selected);
			if (NpcRelationNodeNew.Instance != null)
			{
				NpcRelationNodeNew.Instance.ShowIntroduce(npcid);
			}
		});
		bool flag = WorldManager.Instance.IsPlayer(npcid);
		if (!flag)
		{
			_ = (WorldManager.Instance.GetUnit(npcid) as NpcController).m_Entity.m_NpcPrototype;
		}
		string iconName = (flag ? npcid.ToString() : (WorldManager.Instance.GetUnit(npcid) as NpcController).m_Entity.GetHeadIcon().ToString());
		img_Main.sprite = Tools.GetIconSprite(IconType.IT_HEAD, iconName);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		if (WorldManager.Instance.IsPlayer(npcid))
		{
			txt_Main.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_name);
		}
		else if (npcEntity != null)
		{
			txt_Main.SetLocalText(npcEntity.GetNpcName());
		}
		_zoomIndex = 0;
		contentRect.localScale = _baseZoomScale;
		FigureContentWidthAndHeight();
		relationMapInitialized = true;
		flls_Haogan[0].transform.parent.transform.parent.gameObject.SetActive(!flag);
		if (!flag)
		{
			int haoganValue = RelationShipManager.Instance.GetHaoganValue(npcid, PlayerController.Instance.guid);
			flls_Haogan[0].transform.parent.transform.parent.gameObject.SetActive(haoganValue != 0);
			if (haoganValue != 0)
			{
				string text = ((haoganValue > 0) ? "hao" : "huai");
				Sprite iconSprite = Tools.GetIconSprite(IconType.IT_ExpSprite, text ?? "");
				haoganValue = Mathf.Abs(haoganValue);
				for (int num = 0; num < flls_Haogan.Length; num++)
				{
					flls_Haogan[num].sprite = iconSprite;
					int num2 = ((haoganValue > 25) ? 25 : haoganValue);
					flls_Haogan[num].fillAmount = (float)num2 / 25f;
					haoganValue = Mathf.Clamp(haoganValue - 25, 0, 100);
				}
			}
		}
		btn_Main.onClick.Invoke();
		npcHeadPrefab.transform.SetAsLastSibling();
	}

	private void InitNpcRelationshipMap(List<uint> relations, RELATION_TYPE rType)
	{
		for (int i = 0; i < relations.Count; i++)
		{
			if (rType == RELATION_TYPE.RT_MATE)
			{
				Object.Instantiate(rolePrefab, content).SetRoleUIPosAndRotation(DirectionType.Left, startPos.position, (int)relations[i], RELATION_TYPE.RT_MATE);
				continue;
			}
			RelationLine theLastDirectionLine = GetTheLastDirectionLine(rType);
			int npcID = (int)relations[i];
			theLastDirectionLine.InitRole(npcID, rType);
		}
	}

	private RelationLine GetTheLastDirectionLine(RELATION_TYPE rType)
	{
		RelationLine value = null;
		foreach (KeyValuePair<RELATION_TYPE, RelationLine> item in dic)
		{
			switch (rType)
			{
			case RELATION_TYPE.RT_FATHER:
			case RELATION_TYPE.RT_MOTHER:
				if (item.Key == RELATION_TYPE.RT_FATHER)
				{
					value = item.Value;
				}
				break;
			case RELATION_TYPE.RT_SON:
			case RELATION_TYPE.RT_DAUGHTER:
				if (item.Key == RELATION_TYPE.RT_SON)
				{
					value = GetTheLastLine(item.Value);
				}
				break;
			case RELATION_TYPE.RT_BROTHER:
			case RELATION_TYPE.RT_SISTER:
				if (item.Key == RELATION_TYPE.RT_BROTHER)
				{
					value = GetTheLastLine(item.Value);
				}
				break;
			case RELATION_TYPE.RT_SHIFU:
			case RELATION_TYPE.RT_TUDI:
			case RELATION_TYPE.RT_ENEMY:
			case RELATION_TYPE.RT_FRIEND:
				if (item.Key == rType)
				{
					value = GetTheLastLine(item.Value);
				}
				break;
			}
			if (value != null)
			{
				break;
			}
		}
		if (value == null)
		{
			switch (rType)
			{
			case RELATION_TYPE.RT_FATHER:
				value = ((!dic.TryGetValue(RELATION_TYPE.RT_SHIFU, out value)) ? InstantiateLine(null, rType) : InstantiateLine(value, rType));
				dic.Add(RELATION_TYPE.RT_FATHER, value);
				break;
			case RELATION_TYPE.RT_SHIFU:
			case RELATION_TYPE.RT_BROTHER:
			case RELATION_TYPE.RT_SISTER:
				value = InstantiateLine(value, rType);
				switch (rType)
				{
				case RELATION_TYPE.RT_SHIFU:
					dic.Add(RELATION_TYPE.RT_SHIFU, value);
					break;
				case RELATION_TYPE.RT_BROTHER:
				case RELATION_TYPE.RT_SISTER:
					dic.Add(RELATION_TYPE.RT_BROTHER, value);
					break;
				}
				break;
			case RELATION_TYPE.RT_SON:
			case RELATION_TYPE.RT_DAUGHTER:
			case RELATION_TYPE.RT_TUDI:
				value = ((noRoleLines.Count > 0) ? InstantiateLine(noRoleLines[0], rType) : SetNoRoleLine(rType, startPos.position));
				if (rType == RELATION_TYPE.RT_SON || rType == RELATION_TYPE.RT_DAUGHTER)
				{
					dic.Add(RELATION_TYPE.RT_SON, value);
				}
				else
				{
					dic.Add(RELATION_TYPE.RT_TUDI, value);
				}
				break;
			case RELATION_TYPE.RT_FRIEND:
				value = ((noRoleLines.Count > 0) ? SetNoRoleLine(rType, noRoleLines[0].initPos.position) : SetNoRoleLine(rType, startPos.position));
				dic.Add(RELATION_TYPE.RT_FRIEND, value);
				break;
			case RELATION_TYPE.RT_ENEMY:
				value = ((noRoleLines.Count <= 0) ? SetNoRoleLine(rType, startPos.position) : ((noRoleLines.Count != 1) ? SetNoRoleLine(rType, noRoleLines[1].initPos.position) : SetNoRoleLine(rType, noRoleLines[0].initPos.position)));
				dic.Add(RELATION_TYPE.RT_ENEMY, value);
				break;
			}
			return value;
		}
		if (rType != RELATION_TYPE.RT_FATHER && rType != RELATION_TYPE.RT_MOTHER)
		{
			value = InstantiateLine(value, rType);
		}
		return value;
	}

	private RelationLine SetNoRoleLine(RELATION_TYPE rType, Vector3 initpos)
	{
		RelationLine relationLine = Object.Instantiate(linePrefab, content);
		relationLine.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 360f);
		relationLine.SetLinePositionAndRotation(DirectionType.Down, initpos);
		relationLine.LineIndex = -1;
		RelationLine result = InstantiateLine(relationLine, rType);
		noRoleLines.Add(relationLine);
		return result;
	}

	private RelationLine GetTheLastLine(RelationLine tempLine)
	{
		if (tempLine.NextLine == null)
		{
			return tempLine;
		}
		return GetTheLastLine(tempLine.NextLine);
	}

	private RelationLine InstantiateLine(RelationLine lastLine, RELATION_TYPE rType)
	{
		DirectionType linePosByRelationType = GetLinePosByRelationType(rType);
		RelationLine relationLine = Object.Instantiate(linePrefab, content);
		relationLine.LineType = linePosByRelationType;
		relationLine.RelationType = rType;
		relationLine.LineIndex = ((!(lastLine == null)) ? (lastLine.LineIndex + 1) : 0);
		if (lastLine != null)
		{
			lastLine.NextLine = relationLine;
		}
		Vector3 initPos = ((lastLine == null) ? startPos.position : lastLine.initPos.position);
		relationLine.SetLinePositionAndRotation(linePosByRelationType, initPos);
		return relationLine;
	}

	private DirectionType GetLinePosByRelationType(RELATION_TYPE rELATION_TYPE)
	{
		DirectionType result = DirectionType.None;
		switch (rELATION_TYPE)
		{
		case RELATION_TYPE.RT_FATHER:
		case RELATION_TYPE.RT_MOTHER:
		case RELATION_TYPE.RT_SHIFU:
			result = DirectionType.Up;
			break;
		case RELATION_TYPE.RT_SON:
		case RELATION_TYPE.RT_DAUGHTER:
			result = DirectionType.Left;
			break;
		case RELATION_TYPE.RT_TUDI:
		case RELATION_TYPE.RT_BROTHER:
		case RELATION_TYPE.RT_SISTER:
		case RELATION_TYPE.RT_ENEMY:
		case RELATION_TYPE.RT_FRIEND:
			result = DirectionType.Right;
			break;
		}
		return result;
	}

	private void ZoomContent()
	{
		_zoomIndex++;
		_zoomIndex = ((_zoomIndex <= zoomFactors.Length - 1) ? _zoomIndex : 0);
		ZoomContentSize();
	}

	private void FigureContentWidthAndHeight()
	{
		RelationLine[] array = Object.FindObjectsOfType<RelationLine>();
		foreach (RelationLine relationLine in array)
		{
			switch (relationLine.LineType)
			{
			case DirectionType.Left:
			case DirectionType.Right:
				_contentWidth += relationLine.GetHeight();
				break;
			case DirectionType.Up:
			case DirectionType.Down:
				_contentHeight += relationLine.GetHeight();
				break;
			}
		}
		_contentWidth += 500f;
		_contentHeight += 1500f;
		_contentWidth *= 2f;
		_contentHeight *= 2f;
		contentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _contentWidth);
		contentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _contentHeight);
		_zoomIndex = 1;
		ZoomContentSize();
	}

	private void ZoomContentSize()
	{
		if (_zoomIndex == 3)
		{
			_zoomFactor = 0.25f;
		}
		if (_zoomIndex == 2)
		{
			_zoomFactor = 0.5f;
		}
		if (_zoomIndex == 1)
		{
			_zoomFactor = 0.75f;
		}
		if (_zoomIndex == 0)
		{
			_zoomFactor = 1f;
		}
		_zoomScale = _baseZoomScale * _zoomFactor;
		contentRect.localScale = _zoomScale;
		zoomText.SetLocalText($"{zoomFactors[_zoomIndex] * 100f}%");
	}

	public void SetSelected(GameObject go)
	{
		RelationRole[] componentsInChildren = content.GetComponentsInChildren<RelationRole>();
		if (componentsInChildren == null)
		{
			go.SetActive(value: true);
			return;
		}
		go_Selected.SetActive(value: false);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetSelected(selected: false);
		}
		go.SetActive(value: true);
	}

	public void OnClose()
	{
		_zoomIndex = 0;
		relationMapInitialized = false;
	}
}
