using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PingTuView : Form
{
	public static bool PingTuSuccess;

	public List<RectTransform> blockRects;

	public Button rotateBtn;

	public Button closeBtn;

	public RectTransform content;

	public CanvasScaler canvasScaler;

	public Dictionary<RectTransform, List<RectTransform>> colliderRectDics = new Dictionary<RectTransform, List<RectTransform>>();

	private RectTransform m_DragingRectTransform;

	private Vector2 m_DraginRectOriginPos;

	private Quaternion m_DraginRectOriginRotation;

	public bool RotationBlock;

	public float RotateSpeed = 1f;

	public Sprite activeSprite;

	public Sprite originSprite;

	public Action OnPingTuSuccess;

	public Action OnPingTuFailure;

	private Sequence sequence;

	private bool IsDraging;

	private new void Start()
	{
		PingTuSuccess = false;
		RotationBlock = false;
		canvasScaler = GetComponent<CanvasScaler>();
		foreach (RectTransform blockRect in blockRects)
		{
			UIColliderComponent component = blockRect.transform.GetComponent<UIColliderComponent>();
			component.On_TriggerEnter2D = delegate(Collider2D col)
			{
				AddCollision(blockRect, col.gameObject.GetComponent<RectTransform>());
			};
			component.On_TriggerExit2D = delegate(Collider2D col)
			{
				RemoveCollision(blockRect, col.gameObject.GetComponent<RectTransform>());
			};
			DragComponent dragComponent = blockRect.gameObject.AddComponent<DragComponent>();
			dragComponent.On_BeginDrag = delegate(PointerEventData eventdata)
			{
				OnBlockBeginDrag(blockRect, eventdata);
			};
			dragComponent.On_Drag = delegate(PointerEventData eventdata)
			{
				OnBlockDrag(blockRect, eventdata);
			};
			dragComponent.On_EndDrag = delegate(PointerEventData eventdata)
			{
				OnBlockEndDrag(blockRect, eventdata);
			};
			colliderRectDics[blockRect] = new List<RectTransform>();
		}
		rotateBtn.onClick.AddListener(delegate
		{
			RotationBlock = !RotationBlock;
			if (RotationBlock)
			{
				rotateBtn.GetComponent<Image>().sprite = activeSprite;
			}
			else
			{
				rotateBtn.GetComponent<Image>().sprite = originSprite;
			}
		});
	}

	private new void Update()
	{
	}

	private void AddCollision(RectTransform rectOrigin, RectTransform rectOther)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("AddCollision " + rectOrigin.name + " " + rectOther.name);
		}
		if (!colliderRectDics.TryGetValue(rectOrigin, out var value))
		{
			value = new List<RectTransform>();
			colliderRectDics[rectOrigin] = value;
		}
		if (!value.Contains(rectOther))
		{
			value.Add(rectOther);
		}
	}

	private void RemoveCollision(RectTransform rectOrigin, RectTransform rectOther)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("RemoveCollision " + rectOrigin.name + " " + rectOther.name);
		}
		if (colliderRectDics.TryGetValue(rectOrigin, out var value))
		{
			value.Remove(rectOther);
		}
	}

	private void OnBlockBeginDrag(RectTransform rect, PointerEventData pointerEventData)
	{
		if (sequence == null)
		{
			m_DragingRectTransform = rect;
			m_DraginRectOriginPos = rect.anchoredPosition;
			m_DraginRectOriginRotation = rect.rotation;
			IsDraging = true;
		}
	}

	private void OnBlockDrag(RectTransform rect, PointerEventData pointerEventData)
	{
		if (IsDraging)
		{
			if (!RotationBlock)
			{
				float num = canvasScaler.referenceResolution.x / (float)Screen.width;
				float num2 = canvasScaler.referenceResolution.y / (float)Screen.height;
				rect.anchoredPosition += pointerEventData.delta * ((num < num2) ? num : num2) / content.localScale.x;
			}
			else
			{
				float z = pointerEventData.delta.x * RotateSpeed;
				rect.rotation *= Quaternion.Euler(0f, 0f, z);
			}
		}
	}

	private void OnBlockEndDrag(RectTransform rect, PointerEventData pointerEventData)
	{
		if (colliderRectDics[rect].Count > 0)
		{
			Vector2 pos = rect.anchoredPosition;
			float num = Mathf.Abs(pos.x);
			float num2 = Mathf.Abs(pos.y);
			if (num < content.sizeDelta.x / 2f && num2 < content.sizeDelta.y / 2f)
			{
				Quaternion rotation = rect.rotation;
				sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
				{
					rect.anchoredPosition = Vector2.Lerp(pos, m_DraginRectOriginPos, v);
				}, 1f, 0.25f))
					.Join(DOTween.To(() => 0f, delegate(float v)
					{
						rect.rotation = Quaternion.Lerp(rotation, m_DraginRectOriginRotation, v);
					}, 1f, 0.25f))
					.AppendCallback(delegate
					{
						sequence = null;
					});
			}
		}
		m_DragingRectTransform = null;
		IsDraging = false;
		bool flag = true;
		foreach (KeyValuePair<RectTransform, List<RectTransform>> colliderRectDic in colliderRectDics)
		{
			float num3 = Mathf.Abs(colliderRectDic.Key.anchoredPosition.x);
			float num4 = Mathf.Abs(colliderRectDic.Key.anchoredPosition.y);
			if (colliderRectDic.Value.Count > 0 || num3 >= content.sizeDelta.x / 2f || num4 >= content.sizeDelta.y / 2f)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			OnPingTuSuccess?.Invoke();
			if (Debuger.EnableLog)
			{
				Debuger.Log("PingTu Success");
			}
			HintUILayer.Instance?.PopGetItemMsg(LocalString.tucompleted);
			Tools.ShowItemUsedPop(LocalString.tucompleted);
			PingTuSuccess = true;
			Invoke("OnCloseClick", 2f);
		}
	}

	public void OnCloseClick()
	{
		if (!SafeClose())
		{
			Close();
		}
		if (!PingTuSuccess)
		{
			OnPingTuFailure?.Invoke();
			if (Debuger.EnableLog)
			{
				Debuger.Log("PingTu Failure");
			}
		}
	}
}
