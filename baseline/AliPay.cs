using System.Collections;
using System.Collections.Generic;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;

public class AliPay : MonoBehaviour
{
	private AndroidJavaObject currentActivity_Ali_;

	private AndroidJavaObject currentActivity_Ali
	{
		get
		{
			if (currentActivity_Ali_ == null)
			{
				currentActivity_Ali_ = new AndroidJavaObject("com.alipay.sdk.pay.demo.PayDemoActivity");
			}
			return currentActivity_Ali_;
		}
	}

	public void CallPay()
	{
		StartCoroutine(GetOrderInfo());
	}

	private IEnumerator GetOrderInfo()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("username", UploadFile.username);
		UnityWebRequest request = UnityWebRequest.Post(UploadFile.serverurl + "/getAlipayOrderInfo", dictionary);
		request.timeout = 30;
		yield return request.SendWebRequest();
		string text = JsonMapper.ToObject(request.downloadHandler.text)["info"].ToString();
		currentActivity_Ali.Call("payV2", text);
	}
}
