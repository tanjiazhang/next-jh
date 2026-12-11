using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcRelationNode : NpcBaseNode
{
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

	public Text zoomText;

	[Header("UI Component")]
	public GameObject npcHeadPrefab;

	private bool relationMapInitialized;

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

	private static readonly RELATION_TYPE[] rTypes = new RELATION_TYPE[11]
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

	protected override void Show()
	{
		base.Show();
		if (!relationMapInitialized)
		{
			for (int i = 0; i < rTypes.Length; i++)
			{
				RELATION_TYPE rELATION_TYPE = rTypes[i];
				List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(base._NpcEntity.guid, rELATION_TYPE);
				InitNpcRelationshipMap(relationShipByNpcId, rELATION_TYPE);
			}
			GameObject obj = Object.Instantiate(npcHeadPrefab, startPos.position, Quaternion.identity, content);
			obj.transform.GetChild(2).GetChild(0).GetComponent<Image>()
				.sprite = Tools.GetIconSprite(IconType.IT_HEAD, base._NpcEntity.GetHeadIcon().ToString());
			obj.transform.GetChild(1).GetChild(0).GetComponent<Text>()
				.text = Stringlang.GetStr(base._NpcEntity.m_NpcPrototype.nameId);
			_zoomIndex = 0;
			contentRect.localScale = _baseZoomScale;
			FigureContentWidthAndHeight();
			relationMapInitialized = true;
		}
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

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		_zoomIndex = 0;
		relationMapInitialized = false;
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
		zoomText.text = $"{zoomFactors[_zoomIndex] * 100f}%";
	}
}
