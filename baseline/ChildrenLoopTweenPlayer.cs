using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChildrenLoopTweenPlayer : MonoBehaviour
{
	public enum TweenPlayMode
	{
		Together,
		Interval
	}

	[Header("Play")]
	[SerializeField]
	private bool playOnEnable = true;

	[SerializeField]
	private TweenPlayMode playMode = TweenPlayMode.Interval;

	[SerializeField]
	private float childInterval = 0.08f;

	[SerializeField]
	private bool includeInactiveChildren;

	[SerializeField]
	private bool useUnscaledTime = true;

	[SerializeField]
	private LoopType loopType;

	[Header("Scale")]
	[SerializeField]
	private bool enableScale = true;

	[SerializeField]
	private Vector3 targetScaleMultiplier = new Vector3(1.15f, 1.15f, 1.15f);

	[SerializeField]
	private float scaleDuration = 0.6f;

	[SerializeField]
	private Ease scaleEase = Ease.InOutSine;

	[Header("Position")]
	[SerializeField]
	private bool enablePosition;

	[SerializeField]
	private Vector3 positionOffset = new Vector3(0f, 20f, 0f);

	[SerializeField]
	private float moveDuration = 0.6f;

	[SerializeField]
	private Ease moveEase = Ease.InOutSine;

	[SerializeField]
	private bool useLocalPosition = true;

	[Header("Rotation")]
	[SerializeField]
	private bool enableRotation;

	[SerializeField]
	private Vector3 rotationPerLoop = new Vector3(0f, 0f, 360f);

	[SerializeField]
	private float rotateDuration = 1.2f;

	[SerializeField]
	private Ease rotateEase = Ease.Linear;

	[SerializeField]
	private RotateMode rotateMode = RotateMode.FastBeyond360;

	[Header("Color / Alpha")]
	[SerializeField]
	private bool enableColor;

	[SerializeField]
	private Color targetColor = new Color(1f, 1f, 1f, 0.35f);

	[SerializeField]
	private float colorDuration = 0.6f;

	[SerializeField]
	private Ease colorEase = Ease.InOutSine;

	private readonly List<Transform> children = new List<Transform>();

	private readonly List<Tween> activeTweens = new List<Tween>();

	private readonly Dictionary<Transform, Vector3> originScales = new Dictionary<Transform, Vector3>();

	private readonly Dictionary<Transform, Vector3> originLocalPositions = new Dictionary<Transform, Vector3>();

	private readonly Dictionary<Transform, Vector3> originPositions = new Dictionary<Transform, Vector3>();

	private readonly Dictionary<Transform, Vector3> originLocalEulerAngles = new Dictionary<Transform, Vector3>();

	private readonly Dictionary<Graphic, Color> originGraphicColors = new Dictionary<Graphic, Color>();

	private bool isPaused;

	private bool isPlaying;

	private void OnEnable()
	{
		CacheChildren();
		if (playOnEnable)
		{
			Play();
		}
	}

	private void OnDisable()
	{
		Stop(resetToOrigin: true);
	}

	private void OnDestroy()
	{
		Stop(resetToOrigin: true);
	}

	[ContextMenu("Play")]
	public void Play()
	{
		Stop(resetToOrigin: true);
		CacheChildren();
		for (int i = 0; i < children.Count; i++)
		{
			Transform transform = children[i];
			if (!(transform == null))
			{
				float delay = ((playMode == TweenPlayMode.Interval) ? ((float)i * childInterval) : 0f);
				CreateTweensForChild(transform, delay);
			}
		}
		isPaused = false;
		isPlaying = activeTweens.Count > 0;
	}

	[ContextMenu("Pause")]
	public void Pause()
	{
		if (!isPlaying)
		{
			return;
		}
		for (int i = 0; i < activeTweens.Count; i++)
		{
			if (activeTweens[i] != null && activeTweens[i].IsActive())
			{
				activeTweens[i].Pause();
			}
		}
		isPaused = true;
	}

	[ContextMenu("Resume")]
	public void Resume()
	{
		if (!isPlaying)
		{
			Play();
			return;
		}
		for (int i = 0; i < activeTweens.Count; i++)
		{
			if (activeTweens[i] != null && activeTweens[i].IsActive())
			{
				activeTweens[i].Play();
			}
		}
		isPaused = false;
	}

	[ContextMenu("Stop")]
	public void Stop()
	{
		Stop(resetToOrigin: true);
	}

	public void Stop(bool resetToOrigin)
	{
		for (int i = 0; i < activeTweens.Count; i++)
		{
			if (activeTweens[i] != null && activeTweens[i].IsActive())
			{
				activeTweens[i].Kill();
			}
		}
		activeTweens.Clear();
		isPaused = false;
		isPlaying = false;
		if (resetToOrigin)
		{
			ResetChildren();
		}
	}

	public bool IsPlaying()
	{
		if (isPlaying)
		{
			return !isPaused;
		}
		return false;
	}

	public void SetPaused(bool paused)
	{
		if (paused)
		{
			Pause();
		}
		else
		{
			Resume();
		}
	}

	private void CreateTweensForChild(Transform child, float delay)
	{
		if (enableScale)
		{
			CreateScaleTween(child, delay);
		}
		if (enablePosition)
		{
			CreatePositionTween(child, delay);
		}
		if (enableRotation)
		{
			CreateRotationTween(child, delay);
		}
		if (enableColor)
		{
			CreateColorTweens(child, delay);
		}
	}

	private void CreateScaleTween(Transform child, float delay)
	{
		Vector3 vector = originScales[child];
		Vector3 endValue = new Vector3(vector.x * targetScaleMultiplier.x, vector.y * targetScaleMultiplier.y, vector.z * targetScaleMultiplier.z);
		Tween tween = child.DOScale(endValue, scaleDuration).SetDelay(delay).SetEase(scaleEase)
			.SetUpdate(useUnscaledTime);
		SetLoopType(tween, loopType);
		activeTweens.Add(tween);
	}

	private void CreatePositionTween(Transform child, float delay)
	{
		Tween tween;
		if (useLocalPosition)
		{
			Vector3 endValue = originLocalPositions[child] + positionOffset;
			tween = child.DOLocalMove(endValue, moveDuration).SetDelay(delay).SetEase(moveEase)
				.SetUpdate(useUnscaledTime);
		}
		else
		{
			Vector3 endValue2 = originPositions[child] + positionOffset;
			tween = child.DOMove(endValue2, moveDuration).SetDelay(delay).SetEase(moveEase)
				.SetUpdate(useUnscaledTime);
		}
		SetLoopType(tween, loopType);
		activeTweens.Add(tween);
	}

	private void CreateRotationTween(Transform child, float delay)
	{
		Tween tween = child.DOLocalRotate(rotationPerLoop, rotateDuration, rotateMode).SetDelay(delay).SetRelative(isRelative: true)
			.SetEase(rotateEase)
			.SetUpdate(useUnscaledTime);
		SetLoopType(tween, loopType);
		activeTweens.Add(tween);
	}

	private void CreateColorTweens(Transform child, float delay)
	{
		Graphic component = child.GetComponent<Graphic>();
		if (component != null && originGraphicColors.TryGetValue(component, out var value))
		{
			component.color = value;
			Tween tween = component.DOColor(targetColor, colorDuration).SetDelay(delay).SetEase(colorEase)
				.SetUpdate(useUnscaledTime);
			SetLoopType(tween, loopType);
			activeTweens.Add(tween);
		}
	}

	private void SetLoopType(Tween tween, LoopType loopType)
	{
		tween.SetLoops(-1, loopType);
	}

	private void CacheChildren()
	{
		children.Clear();
		originScales.Clear();
		originLocalPositions.Clear();
		originPositions.Clear();
		originLocalEulerAngles.Clear();
		originGraphicColors.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			if (includeInactiveChildren || child.gameObject.activeInHierarchy)
			{
				children.Add(child);
				originScales[child] = child.localScale;
				originLocalPositions[child] = child.localPosition;
				originPositions[child] = child.position;
				originLocalEulerAngles[child] = child.localEulerAngles;
				Graphic component = child.GetComponent<Graphic>();
				if (component != null)
				{
					originGraphicColors[component] = component.color;
				}
			}
		}
	}

	private void ResetChildren()
	{
		foreach (Transform child in children)
		{
			if (!(child == null))
			{
				if (originScales.TryGetValue(child, out var value))
				{
					child.localScale = value;
				}
				if (originLocalPositions.TryGetValue(child, out var value2))
				{
					child.localPosition = value2;
				}
				if (!useLocalPosition && originPositions.TryGetValue(child, out var value3))
				{
					child.position = value3;
				}
				if (originLocalEulerAngles.TryGetValue(child, out var value4))
				{
					child.localEulerAngles = value4;
				}
				Graphic component = child.GetComponent<Graphic>();
				if (originGraphicColors.TryGetValue(component, out var value5))
				{
					component.color = value5;
				}
			}
		}
	}
}
