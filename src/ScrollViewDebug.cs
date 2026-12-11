using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ScrollViewDebug : MonoBehaviour
{
	public enum ProbeMode
	{
		DiagnoseOnly,
		AutoRecover
	}

	[Header("检测开关")]
	[Tooltip("检测 anchoredPosition / velocity 是否为 NaN 或 Infinity")]
	public bool checkNaN = true;

	[Tooltip("检测速度跑飞")]
	public bool checkVelocity = true;

	[Tooltip("速度超过该值(单位/秒)视为跑飞。正常甩动一般不超过几千")]
	public float velocityLimit = 20000f;

	[Tooltip("检测归一化位置越界且不回弹（推断拖拽状态卡死）")]
	public bool checkStuck = true;

	[Tooltip("归一化位置合法区间下限。正常 0，弹性越界幅度很小")]
	public float normalizedMin = -0.5f;

	[Tooltip("归一化位置合法区间上限。正常 1，弹性越界幅度很小")]
	public float normalizedMax = 1.5f;

	[Tooltip("越界且无触点，连续保持多少帧判定为卡死")]
	public int stuckFrameThreshold = 30;

	[Tooltip("检测拖动过程中 content 尺寸被外部改写（虚拟列表重排特征）")]
	public bool checkContentResize = true;

	[Tooltip("检测归一化位置单帧大跳变（布局重建特征）")]
	public bool checkNormJump = true;

	[Tooltip("单帧归一化位置变化超过该值视为跳变")]
	public float normJumpThreshold = 0.5f;

	[Header("模式")]
	public ProbeMode mode = ProbeMode.AutoRecover;

	[Tooltip("AutoRecover 模式下，同一个 ScrollRect 两次复位的最小间隔(秒)")]
	public float recoverCooldown = 2f;

	[Header("日志")]
	[Tooltip("用 Debug.LogError，release 包也能看到。\n关闭则走 Debuger.LogError，但它在手机上受 GameSaving.openDebug 控制，默认不输出！")]
	public bool useUnityLog = true;

	[Tooltip("同一个 ScrollRect 同类异常日志的最小间隔(秒)")]
	public float logCooldown = 1f;

	[Tooltip("每帧打印一次状态摘要。很吵，仅在需要时打开")]
	public bool verboseLog;

	private ScrollRect sr;

	private bool m_Inited;

	private float m_PrevNormY;

	private float m_PrevNormX;

	private Vector2 m_PrevContentSize;

	private int m_OutFrames;

	private int m_ResizeWhileDrag;

	private int m_JumpCount;

	private float m_LastLogTime = -999f;

	private float m_LastRecoverTime = -999f;

	private bool m_ResumePending;

	private string m_ResumeReason;

	private void Awake()
	{
		sr = GetComponent<ScrollRect>();
		if (sr == null)
		{
			sr = GetComponentInParent<ScrollRect>();
		}
		if (sr == null)
		{
			Debug.LogWarning("[ScrollViewDebug] 未找到 ScrollRect，脚本已自动禁用：" + PathOf(base.transform), this);
			base.enabled = false;
		}
	}

	private void OnEnable()
	{
		m_Inited = false;
		m_OutFrames = 0;
		m_ResizeWhileDrag = 0;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus)
		{
			m_ResumeReason = "OnApplicationPause(false) 从后台返回";
			m_ResumePending = true;
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			m_ResumeReason = "OnApplicationFocus(true) 重新获得焦点";
			m_ResumePending = true;
		}
	}

	private void LateUpdate()
	{
		if (!(sr == null) && !(sr.content == null) && sr.isActiveAndEnabled)
		{
			if (m_ResumePending)
			{
				m_ResumePending = false;
				CheckAfterResume();
			}
			Inspect();
		}
	}

	private void Inspect()
	{
		RectTransform content = sr.content;
		Vector2 anchoredPosition = content.anchoredPosition;
		Vector2 velocity = sr.velocity;
		bool flag = AnyPointerDown();
		bool flag2 = false;
		if (checkNaN)
		{
			flag2 = IsBad(anchoredPosition.x) || IsBad(anchoredPosition.y) || IsBad(velocity.x) || IsBad(velocity.y);
		}
		bool flag3 = false;
		if (checkVelocity && !flag2)
		{
			flag3 = velocity.magnitude > velocityLimit;
		}
		float num = 0f;
		float num2 = 0f;
		bool flag4 = false;
		if (checkStuck || checkNormJump || verboseLog)
		{
			num = sr.horizontalNormalizedPosition;
			num2 = sr.verticalNormalizedPosition;
			flag4 = !IsBad(num) && !IsBad(num2);
		}
		bool flag5 = (checkStuck || checkNormJump) && !flag4;
		bool flag6 = false;
		if (checkStuck && flag4)
		{
			if (sr.horizontal && (num < normalizedMin || num > normalizedMax))
			{
				flag6 = true;
			}
			if (sr.vertical && (num2 < normalizedMin || num2 > normalizedMax))
			{
				flag6 = true;
			}
		}
		bool flag7 = false;
		if (flag6 && !flag)
		{
			m_OutFrames++;
			flag7 = m_OutFrames >= stuckFrameThreshold;
		}
		else
		{
			m_OutFrames = 0;
		}
		Vector2 size = content.rect.size;
		bool flag8 = false;
		if (checkContentResize && m_Inited)
		{
			if ((Mathf.Abs(size.y - m_PrevContentSize.y) > 0.5f || Mathf.Abs(size.x - m_PrevContentSize.x) > 0.5f) && flag)
			{
				m_ResizeWhileDrag++;
				flag8 = m_ResizeWhileDrag >= 2;
			}
			else
			{
				m_ResizeWhileDrag = 0;
			}
		}
		bool flag9 = false;
		if (checkNormJump && m_Inited && flag4)
		{
			if (sr.vertical && Mathf.Abs(num2 - m_PrevNormY) > normJumpThreshold)
			{
				flag9 = true;
			}
			if (sr.horizontal && Mathf.Abs(num - m_PrevNormX) > normJumpThreshold)
			{
				flag9 = true;
			}
			if (flag9)
			{
				m_JumpCount++;
			}
		}
		if (flag4)
		{
			m_PrevNormX = num;
			m_PrevNormY = num2;
		}
		m_PrevContentSize = size;
		m_Inited = true;
		if (!(flag2 || flag3 || flag5 || flag7 || flag8 || flag9))
		{
			if (verboseLog)
			{
				Log($"[ScrollViewDebug] OK {sr.name} pos={anchoredPosition} vel={velocity} hNorm={num:F3} vNorm={num2:F3} contentSize={size} pointerDown={flag}");
			}
			return;
		}
		string text = "";
		if (flag2)
		{
			text += "NaN/Infinity ";
		}
		if (flag3)
		{
			text += "速度跑飞 ";
		}
		if (flag5)
		{
			text += "归一化位置NaN ";
		}
		if (flag7)
		{
			text += "越界不回弹(拖拽卡死) ";
		}
		if (flag8)
		{
			text += "拖动中content被改尺寸 ";
		}
		if (flag9)
		{
			text += "归一化位置跳变 ";
		}
		if (CanLog())
		{
			LogError($"[ScrollViewDebug] 异常：{text}\n  path={PathOf(sr.transform)}\n  pos={anchoredPosition}  vel={velocity}\n  hNorm={num}  vNorm={num2}\n  contentSize={size}  viewSize={GetViewportSize()}\n  movementType={sr.movementType}  inertia={sr.inertia}  elasticity={sr.elasticity}\n  pointerDown={flag}  越界帧数={m_OutFrames}  跳变累计={m_JumpCount}\n  dt={Time.unscaledDeltaTime}  frame={Time.frameCount}");
		}
		if (mode == ProbeMode.AutoRecover)
		{
			TryRecover(flag2 || flag5, flag2);
		}
	}

	private void CheckAfterResume()
	{
		if (sr == null || sr.content == null)
		{
			return;
		}
		Vector2 anchoredPosition = sr.content.anchoredPosition;
		Vector2 velocity = sr.velocity;
		if (IsBad(anchoredPosition.x) || IsBad(anchoredPosition.y) || IsBad(velocity.x) || IsBad(velocity.y))
		{
			LogError($"[ScrollViewDebug] 恢复后检出 NaN —— {m_ResumeReason}\n  path={PathOf(sr.transform)}\n  pos={anchoredPosition}  vel={velocity}\n  dt={Time.unscaledDeltaTime}  frame={Time.frameCount}");
			if (mode == ProbeMode.AutoRecover)
			{
				TryRecover(positionBroken: true, hasNaN: true);
			}
			return;
		}
		float horizontalNormalizedPosition = sr.horizontalNormalizedPosition;
		float verticalNormalizedPosition = sr.verticalNormalizedPosition;
		bool flag = false;
		if (!IsBad(horizontalNormalizedPosition) && !IsBad(verticalNormalizedPosition))
		{
			if (sr.horizontal && (horizontalNormalizedPosition < normalizedMin || horizontalNormalizedPosition > normalizedMax))
			{
				flag = true;
			}
			if (sr.vertical && (verticalNormalizedPosition < normalizedMin || verticalNormalizedPosition > normalizedMax))
			{
				flag = true;
			}
		}
		if (flag)
		{
			LogError($"[ScrollViewDebug] 恢复后位置越界 —— {m_ResumeReason}\n  path={PathOf(sr.transform)}\n  hNorm={horizontalNormalizedPosition}  vNorm={verticalNormalizedPosition}\n  pos={anchoredPosition}  vel={velocity}\n  frame={Time.frameCount}");
			if (mode == ProbeMode.AutoRecover)
			{
				TryRecover(positionBroken: true, hasNaN: false);
			}
		}
		else if (verboseLog)
		{
			Log($"[ScrollViewDebug] 恢复后状态正常 —— {m_ResumeReason} path={PathOf(sr.transform)} vNorm={verticalNormalizedPosition:F3}");
		}
	}

	private void TryRecover(bool positionBroken, bool hasNaN)
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime - m_LastRecoverTime < recoverCooldown)
		{
			return;
		}
		m_LastRecoverTime = unscaledTime;
		LogWarning("[ScrollViewDebug] 执行自愈 -> " + PathOf(sr.transform));
		sr.StopMovement();
		if (hasNaN)
		{
			sr.content.anchoredPosition = Vector2.zero;
		}
		bool flag = sr.enabled;
		sr.enabled = false;
		sr.enabled = flag;
		if (positionBroken)
		{
			float horizontalNormalizedPosition = sr.horizontalNormalizedPosition;
			float verticalNormalizedPosition = sr.verticalNormalizedPosition;
			if (!IsBad(horizontalNormalizedPosition))
			{
				sr.horizontalNormalizedPosition = Mathf.Clamp01(horizontalNormalizedPosition);
			}
			if (!IsBad(verticalNormalizedPosition))
			{
				sr.verticalNormalizedPosition = Mathf.Clamp01(verticalNormalizedPosition);
			}
		}
		m_Inited = false;
		m_OutFrames = 0;
		m_ResizeWhileDrag = 0;
	}

	public void ForceRecover()
	{
		if (!(sr == null))
		{
			sr.StopMovement();
			bool flag = sr.enabled;
			sr.enabled = false;
			sr.enabled = flag;
			m_Inited = false;
			m_OutFrames = 0;
		}
	}

	private static bool IsBad(float v)
	{
		if (!float.IsNaN(v))
		{
			return float.IsInfinity(v);
		}
		return true;
	}

	private Vector2 GetViewportSize()
	{
		if (sr.viewport != null)
		{
			return sr.viewport.rect.size;
		}
		RectTransform rectTransform = sr.transform as RectTransform;
		if (!(rectTransform != null))
		{
			return Vector2.zero;
		}
		return rectTransform.rect.size;
	}

	private static string PathOf(Transform t)
	{
		if (t == null)
		{
			return "(null)";
		}
		string text = t.name;
		Transform parent = t.parent;
		int num = 0;
		while (parent != null && num < 8)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
			num++;
		}
		return text;
	}

	private static bool AnyPointerDown()
	{
		int touchCount = Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			TouchPhase phase = Input.GetTouch(i).phase;
			if (phase != TouchPhase.Ended && phase != TouchPhase.Canceled)
			{
				return true;
			}
		}
		if (touchCount > 0)
		{
			return false;
		}
		return Input.GetMouseButton(0);
	}

	private bool CanLog()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime - m_LastLogTime < logCooldown)
		{
			return false;
		}
		m_LastLogTime = unscaledTime;
		return true;
	}

	private void Log(string msg)
	{
		if (useUnityLog)
		{
			Debuger.Log(msg, this);
		}
	}

	private void LogWarning(string msg)
	{
		if (useUnityLog)
		{
			Debuger.LogWarning(msg, this);
		}
	}

	private void LogError(string msg)
	{
		if (useUnityLog)
		{
			Debuger.LogError(msg, this);
		}
	}
}
