using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Excalibur;

public class ScrollContent : MonoBehaviour
{
	private enum RollType
	{
		Horizontal,
		Vertical
	}

	[Header("UIComponents")]
	[SerializeField]
	private TextMeshProUGUI txt_Page;

	[SerializeField]
	private Button btn_Next;

	[SerializeField]
	private Button btn_Last;

	[SerializeField]
	private Scrollbar bar_Horizontal;

	[SerializeField]
	private Scrollbar bar_Vertical;

	[Header("Value")]
	[SerializeField]
	[Range(0.25f, 5f)]
	private float _autoRollTime = 1f;

	[SerializeField]
	[Range(0.5f, 2.5f)]
	private float _baseDragSpeed = 1f;

	[SerializeField]
	[Range(0.5f, 5f)]
	private float _maxDragSpeed = 2f;

	[SerializeField]
	[Range(10f, 100f)]
	private float stopDistance = 50f;

	[SerializeField]
	private bool _pageRoll;

	[SerializeField]
	private int _countPerPage;

	[SerializeField]
	private RollType _rollType;

	private GridLayoutGroup _layout;

	private RectTransform _rect;

	private PointerMoveListener _listener;

	private bool _dragging;

	private bool _autoRolling;

	private int _row;

	private int _column;

	private int _pageIndex;

	private int _pageCount;

	private int _elementCount;

	private float _rollWidth;

	private float _rollHeight;

	private float _elementWidth;

	private float _elementHeight;

	private float[] _normalizedPositions;

	private float _dragSpeed;

	private float _autoRollSpeed;

	private Vector2 _beginPos;

	private Vector2 _currentPos;

	private Vector2 _targetPos;

	private float _horizontalNormalizedPosition;

	private float _verticalNormalizedPosition;

	private Vector2 _awakePos;

	private int PageIndex
	{
		set
		{
			_pageIndex = value;
			txt_Page.text = $"{_pageIndex + 1}/{_pageCount}";
		}
	}

	private float HorizontalNormalizedPosition
	{
		get
		{
			_horizontalNormalizedPosition = (0f - _rect.anchoredPosition.x) / _rollWidth;
			return _horizontalNormalizedPosition;
		}
	}

	private float VerticalNormalizedPosition
	{
		get
		{
			_verticalNormalizedPosition = _rect.anchoredPosition.y / _rollHeight;
			return _verticalNormalizedPosition;
		}
	}

	private void Awake()
	{
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		_listener = gameObject.AddComponent<PointerMoveListener>();
		_rect = base.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>();
		_layout = _rect.GetComponent<GridLayoutGroup>();
		_rect.pivot = Vector2.up;
		_rect.anchorMin = Vector2.up;
		_rect.anchorMax = Vector2.up;
		_rect.anchoredPosition = Vector2.zero;
		_awakePos = _rect.anchoredPosition;
	}

	private void Start()
	{
		if (btn_Next != null)
		{
			btn_Next.onClick.AddListener(OnNextBtnClick);
		}
		if (btn_Last != null)
		{
			btn_Last.onClick.AddListener(OnLastBtnClick);
		}
		if (bar_Horizontal != null)
		{
			bar_Horizontal.onValueChanged.AddListener(OnHorizontalbarChange);
		}
		if (bar_Vertical != null)
		{
			bar_Vertical.onValueChanged.AddListener(OnVerticalbarChange);
		}
	}

	private void Update()
	{
		if (_dragging)
		{
			_dragSpeed = ((_dragSpeed + Time.deltaTime * 2f > _maxDragSpeed) ? _maxDragSpeed : (_dragSpeed + Time.deltaTime * 2f));
		}
		AutoRoll();
	}

	private void OnEnable()
	{
		_listener.OnPointerDown += OnBeginDrag;
		_listener.OnPointerMove += OnDrag;
		_listener.OnPointerUp += OnEndDrag;
	}

	private void OnDisable()
	{
		_listener.OnPointerDown -= OnBeginDrag;
		_listener.OnPointerMove -= OnDrag;
		_listener.OnPointerUp -= OnEndDrag;
	}

	public void Init(int elementCount)
	{
		if (elementCount <= 0)
		{
			return;
		}
		_rect.anchoredPosition = _awakePos;
		_elementCount = elementCount;
		switch (_layout.constraint)
		{
		case GridLayoutGroup.Constraint.FixedColumnCount:
			_column = _layout.constraintCount;
			_row = Mathf.CeilToInt((float)_elementCount / (float)_column);
			break;
		case GridLayoutGroup.Constraint.FixedRowCount:
			_row = _layout.constraintCount;
			_column = Mathf.CeilToInt((float)_elementCount / (float)_row);
			break;
		}
		_elementWidth = _layout.cellSize.x + _layout.spacing.x;
		_elementHeight = _layout.cellSize.y + _layout.spacing.y;
		_rollWidth = ((_column != 1) ? (_elementWidth * (float)(_column - 1)) : _elementWidth);
		_rollHeight = ((_row != 1) ? (_elementHeight * (float)(_row - 1)) : _elementHeight);
		if (_pageRoll)
		{
			_pageCount = Mathf.CeilToInt((float)_elementCount / (float)_countPerPage);
			int num = ((_rollType == RollType.Horizontal) ? Mathf.CeilToInt((float)_countPerPage / (float)_row) : _column);
			int num2 = ((_rollType == RollType.Horizontal) ? _row : Mathf.CeilToInt((float)_countPerPage / (float)_column));
			_elementWidth *= num;
			_elementHeight *= num2;
		}
		else
		{
			_pageCount = ((_rollType == RollType.Horizontal) ? _column : _row);
		}
		float size = ((_rollType == RollType.Horizontal) ? (_elementWidth / _rollWidth) : (_elementWidth * (float)_column / _elementWidth));
		float size2 = ((_rollType == RollType.Vertical) ? (_elementHeight / _rollHeight) : (_elementHeight * (float)_row / _rollHeight));
		if (bar_Horizontal != null)
		{
			bar_Horizontal.size = size;
		}
		if (bar_Vertical != null)
		{
			bar_Vertical.size = size2;
		}
		_normalizedPositions = new float[_pageCount];
		if (_pageCount == 1)
		{
			_normalizedPositions[0] = ((_rollType == RollType.Horizontal) ? 0f : 1f);
		}
		else
		{
			float num3 = 1f / (float)(_pageCount - 1);
			for (int i = 0; i < _pageCount; i++)
			{
				_normalizedPositions[i] = (float)i * num3;
			}
		}
		IndexOfCloestPosition();
	}

	private void OnBeginDrag(Vector2 pointerPosition)
	{
		_beginPos = pointerPosition;
		_dragSpeed = _baseDragSpeed;
	}

	private void OnDrag(Vector2 pointerPosition)
	{
		_dragging = true;
		_autoRolling = false;
		Vector2 vector = pointerPosition - _beginPos;
		_currentPos = _rect.anchoredPosition;
		float x = _currentPos.x;
		float y = _currentPos.y;
		x = ((_rollType == RollType.Horizontal) ? (x + vector.x * _dragSpeed) : x);
		y = ((_rollType == RollType.Vertical) ? (y + vector.y * _dragSpeed) : y);
		_rect.anchoredPosition = new Vector2(x, y);
		_beginPos = pointerPosition;
		IndexOfCloestPosition();
		UpdateBarValue();
	}

	private void OnEndDrag(Vector2 pointerPosition)
	{
		_dragging = false;
		IndexOfCloestPosition();
		CalclulateTarget();
		_autoRolling = true;
	}

	private void AutoRoll()
	{
		if (!_autoRolling)
		{
			return;
		}
		_currentPos = _rect.anchoredPosition;
		float num = _currentPos.x;
		float num2 = _currentPos.y;
		switch (_rollType)
		{
		case RollType.Horizontal:
			if (Mathf.Abs(_targetPos.x - num) > stopDistance)
			{
				num += _autoRollSpeed * Time.deltaTime;
				if (_autoRollSpeed < 0f)
				{
					num = ((num < _targetPos.x) ? _targetPos.x : num);
				}
				else if (num > _targetPos.x)
				{
					num = ((num > _targetPos.x) ? _targetPos.x : num);
				}
			}
			else
			{
				_autoRolling = false;
				_rect.anchoredPosition = _targetPos;
			}
			break;
		case RollType.Vertical:
			if (Mathf.Abs(_targetPos.y - num2) > stopDistance)
			{
				num2 += _autoRollSpeed * Time.deltaTime;
				num2 = ((!(_autoRollSpeed > 0f)) ? ((num2 < _targetPos.y) ? _targetPos.y : num2) : ((num2 > _targetPos.y) ? _targetPos.y : num2));
			}
			else
			{
				_autoRolling = false;
				_rect.anchoredPosition = _targetPos;
			}
			break;
		}
		_rect.anchoredPosition = new Vector2(num, num2);
		UpdateBarValue();
	}

	private void IndexOfCloestPosition()
	{
		float num = ((_rollType == RollType.Horizontal) ? HorizontalNormalizedPosition : VerticalNormalizedPosition);
		int num2 = 0;
		float num3 = Mathf.Abs(_normalizedPositions[num2] - num);
		for (int i = 0; i < _normalizedPositions.Length; i++)
		{
			float num4 = Mathf.Abs(_normalizedPositions[i] - num);
			if (num4 < num3)
			{
				num2 = i;
				num3 = num4;
			}
		}
		_pageIndex = num2;
		if (_pageRoll)
		{
			PageIndex = _pageIndex;
		}
	}

	private void UpdateBarValue()
	{
		float horizontalNormalizedPosition = HorizontalNormalizedPosition;
		float verticalNormalizedPosition = VerticalNormalizedPosition;
		horizontalNormalizedPosition = ((horizontalNormalizedPosition > 1f) ? 1f : ((horizontalNormalizedPosition < 0f) ? 0f : horizontalNormalizedPosition));
		verticalNormalizedPosition = ((verticalNormalizedPosition > 1f) ? 1f : ((verticalNormalizedPosition < 0f) ? 0f : verticalNormalizedPosition));
		if (bar_Horizontal != null)
		{
			bar_Horizontal.value = horizontalNormalizedPosition;
		}
		if (bar_Vertical != null)
		{
			bar_Vertical.value = verticalNormalizedPosition;
		}
	}

	private void OnHorizontalbarChange(float arg0)
	{
		if (!_dragging && !_autoRolling)
		{
			_currentPos = _rect.anchoredPosition;
			_currentPos.x = (0f - _rollWidth) * arg0;
			_rect.anchoredPosition = _currentPos;
			IndexOfCloestPosition();
		}
	}

	private void OnVerticalbarChange(float arg0)
	{
		if (!_dragging && !_autoRolling)
		{
			_currentPos = _rect.anchoredPosition;
			_currentPos.y = _rollHeight * arg0;
			_rect.anchoredPosition = _currentPos;
			IndexOfCloestPosition();
		}
	}

	private void OnNextBtnClick()
	{
		PageIndex = ((_pageIndex + 1 < _pageCount) ? (_pageIndex + 1) : 0);
		CalclulateTarget();
		_autoRolling = true;
	}

	private void OnLastBtnClick()
	{
		PageIndex = ((_pageIndex - 1 < 0) ? (_pageCount - 1) : (_pageIndex - 1));
		CalclulateTarget();
		_autoRolling = true;
	}

	private void CalclulateTarget()
	{
		_beginPos = _rect.anchoredPosition;
		_targetPos = ((_rollType == RollType.Horizontal) ? new Vector2((0f - _elementWidth) * (float)_pageIndex, _beginPos.y) : new Vector2(_beginPos.x, _elementHeight * (float)_pageIndex));
		_autoRollSpeed = ((_rollType == RollType.Horizontal) ? ((_targetPos.x - _beginPos.x) / _autoRollTime) : ((_targetPos.y - _beginPos.y) / _autoRollTime));
	}

	public void ResetScroll()
	{
		PageIndex = 0;
		CalclulateTarget();
		_autoRolling = true;
	}
}
