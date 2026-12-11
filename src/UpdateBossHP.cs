using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpdateBossHP : MonoSingleton<UpdateBossHP>
{
	[SerializeField]
	private GameObject go_HP;

	[SerializeField]
	private Image fll_Buffer;

	[SerializeField]
	private Image fll_HP;

	[SerializeField]
	private Image img_HPBG;

	[SerializeField]
	private Image fll_QiDun;

	[SerializeField]
	private TextMeshProUGUI txt_Boss;

	[SerializeField]
	private TextMeshProUGUI txt_Repeat;

	[SerializeField]
	private BuffContainer bossBuff;

	[SerializeField]
	private Sprite[] sp_Hp;

	[SerializeField]
	private Sprite[] sp_Hpbuffer;

	[SerializeField]
	private Slider slider_HpLight;

	private bool battling;

	private int maxHp;

	private NpcController npc;

	public long guid = -1L;

	private const int DefaultHpPerCount = 2500;

	private int HpPerCount = 2500;

	private float m_FrezzBufferTime;

	private int lastRepeat = int.MaxValue;

	protected override void Awake()
	{
		base.Awake();
		battling = false;
		go_HP.SetActive(value: false);
		fll_QiDun.fillAmount = 0f;
	}

	private void Update()
	{
		if (m_FrezzBufferTime > 0f)
		{
			m_FrezzBufferTime -= Time.deltaTime;
		}
		else if (fll_Buffer.fillAmount - fll_HP.fillAmount > 0.005f)
		{
			fll_Buffer.fillAmount = Mathf.Lerp(fll_Buffer.fillAmount, fll_HP.fillAmount, Time.deltaTime * 3.5f);
		}
		else
		{
			fll_Buffer.fillAmount = fll_HP.fillAmount;
		}
	}

	public void SetBoss(long npcid = 0L)
	{
		if (npcid <= 0 && guid != -1)
		{
			if (go_HP.activeSelf)
			{
				go_HP.SetActive(value: false);
			}
			if (bossBuff.gameObject.activeSelf)
			{
				bossBuff.gameObject.SetActive(value: false);
			}
			if (guid == -1)
			{
				return;
			}
			guid = -1L;
			maxHp = -1;
			battling = false;
			npc = null;
		}
		guid = npcid;
		NpcController npcController = WorldManager.Instance.GetUnit(guid) as NpcController;
		if (npcController == null || (npc != null && npcController.m_DistanceSqr2Player > npc.m_DistanceSqr2Player))
		{
			return;
		}
		npc = npcController;
		bossBuff.SetBuffOwner(npc);
		maxHp = npc.m_NpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		int attriResult = npc.m_NpcEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
		int num = Mathf.FloorToInt((float)maxHp / (float)(2500 + npc.m_NpcEntity.jingjieGangLevel * 500));
		if (num <= 0)
		{
			num = 1;
		}
		HpPerCount = Mathf.CeilToInt((float)maxHp / (float)num);
		int num2 = Mathf.CeilToInt((float)attriResult / (float)HpPerCount);
		int num3 = (num2 - 1) % sp_Hp.Length;
		fll_HP.sprite = sp_Hp[num3];
		txt_Repeat.SetLocalText($"x{num2}");
		if (num2 > 1)
		{
			img_HPBG.fillAmount = 1f;
			int num4 = ((num3 - 1 < 0) ? (sp_Hp.Length - 1) : (num3 - 1));
			img_HPBG.sprite = sp_Hp[num4];
		}
		else
		{
			if (txt_Repeat.gameObject.activeSelf)
			{
				txt_Repeat.SetLocalText(string.Empty);
			}
			img_HPBG.fillAmount = 0f;
		}
		fll_Buffer.sprite = sp_Hpbuffer[num3];
		fll_HP.fillAmount = (float)(attriResult - HpPerCount * (num2 - 1)) / (float)HpPerCount;
		slider_HpLight.SetActivate((double)fll_HP.fillAmount <= 0.99);
		slider_HpLight.value = fll_HP.fillAmount;
		if (num2 < lastRepeat)
		{
			fll_Buffer.fillAmount = 1f;
			m_FrezzBufferTime = 0.5f;
		}
		else if (fll_Buffer.fillAmount < fll_HP.fillAmount)
		{
			fll_Buffer.fillAmount = fll_HP.fillAmount;
		}
		txt_Boss.SetLocalText(npc.m_NpcEntity.GetNpcName());
		if (!go_HP.activeSelf)
		{
			go_HP.SetActive(value: true);
		}
		bossBuff.gameObject.SetActive(value: true);
		battling = true;
		lastRepeat = num2;
	}

	public void SetBossQiDunUI(bool visible, float value = 0f)
	{
		if (fll_QiDun.gameObject.activeSelf != visible)
		{
			fll_QiDun.gameObject.SetActive(visible);
		}
		if (fll_QiDun.gameObject.activeSelf)
		{
			fll_QiDun.fillAmount = value;
		}
	}

	private void OnDisable()
	{
		guid = -1L;
		maxHp = -1;
		battling = false;
		npc = null;
	}
}
