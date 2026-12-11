using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class HeadTip : Form
{
	public static Queue<HeadTip> headTipList = new Queue<HeadTip>();

	public MeshRenderer MeshType;

	private Vector3 _from;

	private Vector3 _to;

	private bool _bBegin;

	private float _lastTime;

	private float _scale;

	private float _scaleTime;

	public GameObject gbBaojiDi;

	[HideInInspector]
	public float alpha = 1f;

	private HeadTipType mType;

	private string mDes = "";

	private List<UIItemData> mData = new List<UIItemData>();

	private NUMColor m_NumColor;

	private float countX = 3f;

	private float countY = 4f;

	private Vector2 singleTexSize;

	private Quaternion m_Quaternion;

	public float time = 0.7f;

	public float g = -10f;

	private Vector3 speed;

	private Vector3 Gravity;

	private float m_alltime;

	private float m_disTime;

	private bool m_bIsHero;

	private float dTime;

	public NUMColor NumColor
	{
		get
		{
			return m_NumColor;
		}
		set
		{
			m_NumColor = value;
		}
	}

	public HeadTipType Type
	{
		get
		{
			return mType;
		}
		set
		{
			mType = value;
			if (mType == HeadTipType.None)
			{
				MeshType.enabled = false;
			}
			else
			{
				MeshType.enabled = true;
				int num = (int)mType % (int)countX;
				int num2 = 3 - (int)mType / 3;
				float y = 0.25f * (float)num2;
				float x = (float)num / countX;
				MeshType.material.SetTextureOffset("_MainTex", new Vector2(x, y));
			}
			gbBaojiDi.SetActive(mType == HeadTipType.BaoJi || mType == HeadTipType.BaoJi1);
		}
	}

	public string Description
	{
		get
		{
			return mDes;
		}
		set
		{
			mDes = value;
			mData.Clear();
			for (int i = 0; i < mDes.Length; i++)
			{
				NumData numData = new NumData();
				numData.color = m_NumColor;
				numData.data = mDes[i];
				mData.Add(numData);
			}
		}
	}

	protected override void Awake()
	{
		singleTexSize = new Vector2(1f / countX, 1f / countY);
		MeshType.material.mainTextureScale = singleTexSize;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_HEADTIP;
	}

	protected override void Start()
	{
	}

	public void Begin(Vector3 from, Vector3 to, bool isHero)
	{
		m_bIsHero = isHero;
		if (isHero)
		{
			m_alltime = 0.6f;
			m_disTime = 0.2f;
		}
		else
		{
			m_alltime = 0.7f;
			m_disTime = 0.2f;
		}
		alpha = 1f;
		base.transform.position = from;
		_from = from;
		_to = to;
		_lastTime = RealTime.time;
		dTime = 0f;
		_bBegin = true;
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material.SetFloat("_Alpha", 1f);
		}
		speed = new Vector3((to.x - from.x) / time, (to.y - from.y) / time - 1.5f * g * time, (to.z - from.z) / time);
		Gravity = Vector3.zero;
		base.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		StartCoroutine(WaitForPlayAinm(base.gameObject, isHero, mType));
	}

	protected override void Update()
	{
		Vector3 forward = Camera.main.transform.forward;
		m_Quaternion = Quaternion.LookRotation(forward);
		if (_bBegin && RealTime.time - _lastTime > 0.4f)
		{
			if (RealTime.time - _lastTime > m_alltime)
			{
				float num = 1f - (RealTime.time - _lastTime - m_alltime) / m_disTime;
				MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].material.SetFloat("_Alpha", num);
				}
				if (num < 0.01f)
				{
					_bBegin = false;
					if (headTipList.Count > 0)
					{
						headTipList.Dequeue();
					}
					HintUILayer.Instance._ObjectHeadTip.FreeObj(this);
				}
			}
			Gravity.y = g * (dTime += Time.fixedDeltaTime);
			base.transform.Translate(speed * Time.fixedDeltaTime);
			base.transform.Translate(Gravity * Time.fixedDeltaTime);
		}
		base.transform.rotation = m_Quaternion;
	}

	public static IEnumerator WaitForPlayAinm(GameObject go, bool isHero, HeadTipType mType)
	{
		if (isHero)
		{
			if (mType != HeadTipType.BaoJi)
			{
			}
		}
		else
		{
			_ = mType;
		}
		yield return new WaitForSeconds(0.3f);
		yield return new WaitForSeconds(0.05f);
	}
}
