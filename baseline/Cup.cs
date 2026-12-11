using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Cup : MonoBehaviour
{
	public int maxNum = 10;

	public Image imageFill;

	public RectTransform imagetop;

	public int id;

	public Text m_text;

	private int m_currentNum;

	private int m_rightNum;

	public int CurrentNum => m_currentNum;

	public void Init(int num, int rightNum)
	{
		m_currentNum = num;
		m_rightNum = rightNum;
		Show(bAnim: false);
	}

	public void Add(int num)
	{
		m_currentNum += num;
		Show();
	}

	public void Reduce(int num)
	{
		m_currentNum -= num;
		Show();
	}

	public bool IsRight()
	{
		if (m_rightNum < 0)
		{
			return true;
		}
		return m_currentNum == m_rightNum;
	}

	private void Show(bool bAnim = true)
	{
		float num = (float)m_currentNum / (float)maxNum;
		m_text.text = $"{m_currentNum}g/{maxNum}g";
		imagetop.sizeDelta = new Vector2(97f, imagetop.sizeDelta.y);
		if (bAnim)
		{
			StartCoroutine(Exe(num));
			return;
		}
		imageFill.fillAmount = num;
		imagetop.anchoredPosition = new Vector2(imagetop.anchoredPosition.x, -75f + 135f * imageFill.fillAmount);
	}

	private IEnumerator Exe(float rate)
	{
		float from = imageFill.fillAmount;
		float animationEndTime = Time.time + 1f;
		float time = 0f;
		while (animationEndTime > Time.time)
		{
			time += Time.deltaTime;
			Vector3 vector = Vector3.Lerp(new Vector3(from, imagetop.anchoredPosition.y, imagetop.sizeDelta.x), new Vector3(rate, -75f + 135f * imageFill.fillAmount, 97f + 27f * rate), time);
			imageFill.fillAmount = vector.x;
			imagetop.anchoredPosition = new Vector2(imagetop.anchoredPosition.x, vector.y);
			if (imageFill.fillAmount < 0.001f)
			{
				imagetop.gameObject.SetActive(value: false);
			}
			else
			{
				imagetop.gameObject.SetActive(value: true);
			}
			yield return new WaitForEndOfFrame();
		}
	}
}
