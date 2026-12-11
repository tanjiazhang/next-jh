using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;

public class PopCenterMsg : MonoBehaviour
{
	private static PopCenterMsg instance;

	[SerializeField]
	private Transform popPrefab;

	[SerializeField]
	private Transform start;

	[SerializeField]
	private Transform end;

	[Range(0.25f, 3f)]
	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private Ease ease = Ease.InOutSine;

	private List<Transform> m_Queue = new List<Transform>();

	private List<string> msgs = new List<string>();

	public static PopCenterMsg Instance
	{
		get
		{
			if (instance == null)
			{
				CommonTipView.Instance.m_CenterPop.SetActivate(active: true);
			}
			return instance;
		}
	}

	private void Awake()
	{
		instance = this;
		popPrefab.SetActivate(active: false);
		m_Queue.Add(popPrefab);
	}

	public void PopMsg(string msg)
	{
		if (!msgs.Contains(msg))
		{
			msgs.Add(msg);
			Transform transform = DeQueue();
			transform.localPosition = start.localPosition;
			transform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(msg);
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(0.25f)
				.Append(transform.DOLocalMoveY(end.localPosition.y, duration).SetEase(ease))
				.AppendCallback(delegate
				{
					EnEqueue(transform);
					msgs.Remove(msg);
				});
		}
	}

	public Transform DeQueue()
	{
		if (m_Queue.Count == 0)
		{
			return Object.Instantiate(popPrefab.gameObject, base.transform).transform;
		}
		Transform obj = m_Queue[0];
		obj.SetActivate(active: true);
		m_Queue.RemoveAt(0);
		return obj;
	}

	public void EnEqueue(Transform go)
	{
		go.SetActivate(active: false);
		m_Queue.Add(go);
	}
}
