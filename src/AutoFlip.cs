using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MiJiBookView))]
public class AutoFlip : MonoBehaviour
{
	public FlipMode Mode;

	public float PageFlipTime = 1f;

	public float TimeBetweenPages = 1f;

	public float DelayBeforeStarting;

	public bool AutoStartFlip = true;

	public MiJiBookView ControledBook;

	public int AnimationFramesCount = 40;

	private bool isFlipping;

	private void Start()
	{
		if (!ControledBook)
		{
			ControledBook = GetComponent<MiJiBookView>();
		}
		if (AutoStartFlip)
		{
			StartFlipping();
		}
		ControledBook.OnFlip.AddListener(PageFlipped);
	}

	private void PageFlipped()
	{
		isFlipping = false;
	}

	public void StartFlipping()
	{
		StartCoroutine(FlipToEnd());
	}

	public void FlipRightPage()
	{
		if (!isFlipping && ControledBook.CurrentPage < ControledBook.TotalPageCount)
		{
			ControledBook.interactable = false;
			isFlipping = true;
			float frameTime = PageFlipTime / (float)AnimationFramesCount;
			float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2f;
			float num = (ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2f * 0.9f;
			float h = Mathf.Abs(ControledBook.EndBottomRight.y) * 0.9f;
			float dx = num * 2f / (float)AnimationFramesCount;
			StartCoroutine(FlipRTL(xc, num, h, frameTime, dx));
		}
	}

	public void FlipLeftPage()
	{
		if (!isFlipping && ControledBook.CurrentPage > 2)
		{
			ControledBook.interactable = false;
			isFlipping = true;
			float frameTime = PageFlipTime / (float)AnimationFramesCount;
			float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2f;
			float num = (ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2f * 0.9f;
			float h = Mathf.Abs(ControledBook.EndBottomRight.y) * 0.9f;
			float dx = num * 2f / (float)AnimationFramesCount;
			StartCoroutine(FlipLTR(xc, num, h, frameTime, dx));
		}
	}

	private IEnumerator FlipToEnd()
	{
		yield return new WaitForSecondsRealtime(DelayBeforeStarting);
		float frameTime = PageFlipTime / (float)AnimationFramesCount;
		float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2f;
		float xl = (ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2f * 0.9f;
		float h = Mathf.Abs(ControledBook.EndBottomRight.y) * 0.9f;
		float dx = xl * 2f / (float)AnimationFramesCount;
		FlipMode mode = Mode;
		if (mode != FlipMode.RightToLeft)
		{
			if (mode == FlipMode.LeftToRight)
			{
				while (ControledBook.CurrentPage > 0)
				{
					StartCoroutine(FlipLTR(xc, xl, h, frameTime, dx));
					yield return new WaitForSecondsRealtime(TimeBetweenPages);
				}
			}
		}
		else
		{
			while (ControledBook.CurrentPage < ControledBook.TotalPageCount)
			{
				StartCoroutine(FlipRTL(xc, xl, h, frameTime, dx));
				yield return new WaitForSecondsRealtime(TimeBetweenPages);
			}
		}
	}

	private IEnumerator FlipRTL(float xc, float xl, float h, float frameTime, float dx)
	{
		float x = xc + xl;
		float y = (0f - h) / (xl * xl) * (x - xc) * (x - xc);
		ControledBook.DragRightPageToPoint(new Vector3(x, y, 0f));
		for (int i = 0; i < AnimationFramesCount; i++)
		{
			y = (0f - h) / (xl * xl) * (x - xc) * (x - xc);
			ControledBook.UpdateBookRTLToPoint(new Vector3(x, y, 0f));
			yield return new WaitForSecondsRealtime(frameTime);
			x -= dx;
		}
		ControledBook.ReleasePage();
	}

	private IEnumerator FlipLTR(float xc, float xl, float h, float frameTime, float dx)
	{
		float x = xc - xl;
		float y = (0f - h) / (xl * xl) * (x - xc) * (x - xc);
		ControledBook.DragLeftPageToPoint(new Vector3(x, y, 0f));
		for (int i = 0; i < AnimationFramesCount; i++)
		{
			y = (0f - h) / (xl * xl) * (x - xc) * (x - xc);
			ControledBook.UpdateBookLTRToPoint(new Vector3(x, y, 0f));
			yield return new WaitForSecondsRealtime(frameTime);
			x += dx;
		}
		ControledBook.ReleasePage();
	}
}
