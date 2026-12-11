using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JieSuanPanel : MonoBehaviour
{
	public HuaShanLunJianView huashanView;

	public RectTransform win;

	public RectTransform lose;

	public TextMeshProUGUI text;

	public Image image;

	public Button button;

	public TextMeshProUGUI timeText;

	public List<Sprite> sprites;

	private float limitTime = 10f;

	private void Awake()
	{
		button.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
			huashanView.ShowMain(this);
			Singleton<HuaShanLunJianManager>.Instance.isJieSuaning = false;
		});
	}

	public void Open(bool isWin)
	{
		limitTime = 10f;
		win.SetActivate(isWin);
		lose.SetActivate(!isWin);
		string text = (isWin ? "fff846" : "dc3536");
		int num = (isWin ? 3 : (-1));
		int score = Singleton<HuaShanLunJianManager>.Instance.score;
		score = Math.Max(score + num, 0);
		int index = 0;
		string text2 = ((num > 0) ? ("+" + num) : num.ToString());
		this.text.SetLocalText($"{Singleton<HuaShanLunJianManager>.Instance.GetTitle(score, out index)}      {score}   <color=#{text}>{text2}</color>");
		image.sprite = sprites[index];
		string account = Singleton<HuaShanLunJianManager>.Instance.account;
		ZrData myBattleZr = Singleton<HuaShanLunJianManager>.Instance.myBattleZr;
		long num2 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		int num3 = (isWin ? 1 : 0);
		string text3 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(account + score + myBattleZr.zr_id + num3 + num2 + "digua");
		string[] array = new string[6]
		{
			"acc_uin=" + account,
			$"jifen={score}",
			$"zr_id={myBattleZr.zr_id}",
			$"is_win={num3}",
			$"time={num2}",
			"code=" + text3
		};
		Singleton<HuaShanLunJianManager>.Instance.UploadResult(array, delegate
		{
			huashanView.mainPanel.ShowScore();
		});
		ClearData();
	}

	private void Update()
	{
		limitTime -= Time.unscaledDeltaTime;
		timeText.SetLocalText(LocalString.timeout2 + $"{(int)limitTime}");
		if (limitTime < 0f)
		{
			button.onClick?.Invoke();
		}
	}

	private void ClearData()
	{
		Singleton<HuaShanLunJianManager>.Instance.ClearLocalData();
	}
}
