using System.Collections;
using System.Collections.Generic;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;

public class WXPay : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CallPay()
	{
		StartCoroutine(GetwxOrderInfo());
	}

	private IEnumerator GetwxOrderInfo()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("username", UploadFile.username);
		UnityWebRequest request = UnityWebRequest.Post("http://47.98.212.219:3980/getWXpayOrderInfo", dictionary);
		request.timeout = 300;
		yield return request.SendWebRequest();
		string text = JsonMapper.ToObject(request.downloadHandler.text)["info"].ToJson();
		new AndroidJavaObject("com.alipay.sdk.pay.demo.MainActivity").Call("Pay", text);
		if (Debuger.EnableLog)
		{
			Debuger.Log(text);
		}
	}
}
