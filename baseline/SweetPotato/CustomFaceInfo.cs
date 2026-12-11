using System.Collections.Generic;
using LitJson;

namespace SweetPotato;

public class CustomFaceInfo
{
	public List<CustomFaceNode> faceNodes = new List<CustomFaceNode>();

	public int hairId;

	public int hairColor;

	public int eyelid = 1;

	public int eyebrow = 9;

	public int eyeliner = 3;

	public int lips = 1;

	public int Eye_Brow = 10;

	public int Eye_lris = 1;

	public int Eyeliner = 8;

	public int Eyeshadow = 8;

	public int Lips = 1;

	public int Face = 8;

	public int TattooMap = 1;

	public float IrisUVRadius = 0.168f;

	public float PupilScale = 0.62f;

	public float IrisBrightness = 1.4f;

	public float EyebrowSizeBias_X = 307.7f;

	public float EyebrowSizeBias_Y = 110.9f;

	public float EyebrowSizeBias_Z = 488f;

	public float EyebrowSizeBias_W = 574.9f;

	public float EyebrowScaleRotator_X = 0.8f;

	public float EyebrowScaleRotator_Y = 1.21f;

	public float EyebrowScaleRotator_Z = -0.06f;

	public float EyelidTopColorTint_W = 1f;

	public float EyebrowColorLevel_X = 1f;

	public float EyebrowColorLevel_Y = 0.7f;

	public float color_R = 0.062f;

	public float color_G = 0.047f;

	public float color_B = 0.03921f;

	public float EyelinerSizeBias_X = 465.7f;

	public float EyelinerSizeBias_Y = 79.9f;

	public float EyelinerSizeBias_Z = 280.2f;

	public float EyelinerSizeBias_W = 552.4f;

	public float EyeshadowSizeBias_X = 472.1f;

	public float EyeshadowSizeBias_Y = 82f;

	public float EyeshadowSizeBias_Z = 277.3f;

	public float EyeshadowSizeBias_W = 552.7f;

	public float EyeshadowColorTint_X;

	public float EyeshadowColorTint_Y;

	public float EyeshadowColorTint_Z;

	public float EyeshadowColorTint_W;

	public float LipsSizeBias_X = 248.4f;

	public float LipsSizeBias_Y = 94.8f;

	public float LipsSizeBias_Z = 390.6f;

	public float LipsSizeBias_W = 291.3f;

	public float LipsColorTint_X = 1.77f;

	public float LipsColorTint_Y = 0.11f;

	public float LipsColorTint_Z = 0.06f;

	public float LipsColorTint_W = 0.48f;

	public float TattooScaleRotator_X = 0.5f;

	public float TattooScaleRotator_Y = 0.5f;

	public float TattooScaleRotator_Z = 0.5f;

	public float TattooSizeBias_X = 253.8f;

	public float TattooSizeBias_Y = 279.6f;

	public float TattooSizeBias_Z = 210.4f;

	public float TattooSizeBias_W = 377f;

	public float TattooColorTint_X;

	public float TattooColorTint_Y;

	public float TattooColorTint_Z;

	public float TattooColorTint_W;

	public float MainColor_R = 1.62f;

	public float MainColor_G = 1.62f;

	public float MainColor_B = 1.62f;

	public float LobeMix = 0.536f;

	public CustomFaceInfo Clone()
	{
		CustomFaceInfo customFaceInfo = (CustomFaceInfo)MemberwiseClone();
		if (faceNodes != null)
		{
			customFaceInfo.faceNodes = new List<CustomFaceNode>();
			foreach (CustomFaceNode faceNode in faceNodes)
			{
				if (faceNode != null)
				{
					CustomFaceNode customFaceNode = new CustomFaceNode();
					customFaceNode.faceNodeName = faceNode.faceNodeName;
					customFaceNode.faceNodeType = faceNode.faceNodeType;
					customFaceNode.faceParam = faceNode.faceParam;
					customFaceInfo.faceNodes.Add(customFaceNode);
				}
			}
		}
		return customFaceInfo;
	}

	public void Save(JsonWriterWrap data)
	{
		if (faceNodes.Count > 0)
		{
			JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_CustomFaceInfo");
			jsonWriterWrap.WriteObjectStart();
			jsonWriterWrap.WritePropertyJson("faceNodes", faceNodes);
			jsonWriterWrap.WriteProperty("hairId", hairId);
			jsonWriterWrap.WriteProperty("hairColor", hairColor);
			jsonWriterWrap.WriteProperty("eyelid", eyelid);
			jsonWriterWrap.WriteProperty("eyebrow", eyebrow);
			jsonWriterWrap.WriteProperty("eyeliner", eyeliner);
			jsonWriterWrap.WriteProperty("lips", lips);
			jsonWriterWrap.WriteProperty("color_R", color_R);
			jsonWriterWrap.WriteProperty("color_G", color_G);
			jsonWriterWrap.WriteProperty("color_B", color_B);
			jsonWriterWrap.WriteProperty("Eye_Brow", Eye_Brow);
			jsonWriterWrap.WriteProperty("Eye_lris", Eye_lris);
			jsonWriterWrap.WriteProperty("Eyeliner", Eyeliner);
			jsonWriterWrap.WriteProperty("Eyeshadow", Eyeshadow);
			jsonWriterWrap.WriteProperty("Lips", Lips);
			jsonWriterWrap.WriteProperty("Face", Face);
			jsonWriterWrap.WriteProperty("TattooMap", TattooMap);
			jsonWriterWrap.WriteProperty("IrisUVRadius", IrisUVRadius);
			jsonWriterWrap.WriteProperty("PupilScale", PupilScale);
			jsonWriterWrap.WriteProperty("IrisBrightness", IrisBrightness);
			jsonWriterWrap.WriteProperty("EyebrowSizeBias_X", EyebrowSizeBias_X);
			jsonWriterWrap.WriteProperty("EyebrowSizeBias_Y", EyebrowSizeBias_Y);
			jsonWriterWrap.WriteProperty("EyebrowSizeBias_Z", EyebrowSizeBias_Z);
			jsonWriterWrap.WriteProperty("EyebrowSizeBias_W", EyebrowSizeBias_W);
			jsonWriterWrap.WriteProperty("EyebrowScaleRotator_X", EyebrowScaleRotator_X);
			jsonWriterWrap.WriteProperty("EyebrowScaleRotator_Y", EyebrowScaleRotator_Y);
			jsonWriterWrap.WriteProperty("EyebrowScaleRotator_Z", EyebrowScaleRotator_Z);
			jsonWriterWrap.WriteProperty("EyelidTopColorTint_W", EyelidTopColorTint_W);
			jsonWriterWrap.WriteProperty("EyebrowColorLevel_X", EyebrowColorLevel_X);
			jsonWriterWrap.WriteProperty("EyebrowColorLevel_Y", EyebrowColorLevel_Y);
			jsonWriterWrap.WriteProperty("EyelinerSizeBias_X", EyelinerSizeBias_X);
			jsonWriterWrap.WriteProperty("EyelinerSizeBias_Y", EyelinerSizeBias_Y);
			jsonWriterWrap.WriteProperty("EyelinerSizeBias_Z", EyelinerSizeBias_Z);
			jsonWriterWrap.WriteProperty("EyelinerSizeBias_W", EyelinerSizeBias_W);
			jsonWriterWrap.WriteProperty("EyeshadowSizeBias_X", EyeshadowSizeBias_X);
			jsonWriterWrap.WriteProperty("EyeshadowSizeBias_Y", EyeshadowSizeBias_Y);
			jsonWriterWrap.WriteProperty("EyeshadowSizeBias_Z", EyeshadowSizeBias_Z);
			jsonWriterWrap.WriteProperty("EyeshadowSizeBias_W", EyeshadowSizeBias_W);
			jsonWriterWrap.WriteProperty("EyeshadowColorTint_X", EyeshadowColorTint_X);
			jsonWriterWrap.WriteProperty("EyeshadowColorTint_Y", EyeshadowColorTint_Y);
			jsonWriterWrap.WriteProperty("EyeshadowColorTint_Z", EyeshadowColorTint_Z);
			jsonWriterWrap.WriteProperty("EyeshadowColorTint_W", EyeshadowColorTint_W);
			jsonWriterWrap.WriteProperty("LipsSizeBias_X", LipsSizeBias_X);
			jsonWriterWrap.WriteProperty("LipsSizeBias_Y", LipsSizeBias_Y);
			jsonWriterWrap.WriteProperty("LipsSizeBias_Z", LipsSizeBias_Z);
			jsonWriterWrap.WriteProperty("LipsSizeBias_W", LipsSizeBias_W);
			jsonWriterWrap.WriteProperty("LipsColorTint_X", LipsColorTint_X);
			jsonWriterWrap.WriteProperty("LipsColorTint_Y", LipsColorTint_Y);
			jsonWriterWrap.WriteProperty("LipsColorTint_Z", LipsColorTint_Z);
			jsonWriterWrap.WriteProperty("LipsColorTint_W", LipsColorTint_W);
			jsonWriterWrap.WriteProperty("TattooScaleRotator_X", TattooScaleRotator_X);
			jsonWriterWrap.WriteProperty("TattooScaleRotator_Y", TattooScaleRotator_Y);
			jsonWriterWrap.WriteProperty("TattooScaleRotator_Z", TattooScaleRotator_Z);
			jsonWriterWrap.WriteProperty("TattooSizeBias_X", TattooSizeBias_X);
			jsonWriterWrap.WriteProperty("TattooSizeBias_Y", TattooSizeBias_Y);
			jsonWriterWrap.WriteProperty("TattooSizeBias_Z", TattooSizeBias_Z);
			jsonWriterWrap.WriteProperty("TattooSizeBias_W", TattooSizeBias_W);
			jsonWriterWrap.WriteProperty("TattooColorTint_X", TattooColorTint_X);
			jsonWriterWrap.WriteProperty("TattooColorTint_Y", TattooColorTint_Y);
			jsonWriterWrap.WriteProperty("TattooColorTint_Z", TattooColorTint_Z);
			jsonWriterWrap.WriteProperty("TattooColorTint_W", TattooColorTint_W);
			jsonWriterWrap.WriteProperty("MainColor_R", MainColor_R);
			jsonWriterWrap.WriteProperty("MainColor_G", MainColor_G);
			jsonWriterWrap.WriteProperty("MainColor_B", MainColor_B);
			jsonWriterWrap.WriteProperty("LobeMix", LobeMix);
			jsonWriterWrap.WriteEndObject();
		}
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_CustomFaceInfo"))
		{
			if (data["m_CustomFaceInfo"].ContainsKey("faceNodes"))
			{
				faceNodes = JsonMapper.ToObject<List<CustomFaceNode>>(data["m_CustomFaceInfo"]["faceNodes"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("hairId"))
			{
				hairId = (int)data["m_CustomFaceInfo"]["hairId"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("hairColor"))
			{
				hairColor = (int)data["m_CustomFaceInfo"]["hairColor"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("eyelid"))
			{
				eyelid = (int)data["m_CustomFaceInfo"]["eyelid"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("eyebrow"))
			{
				eyebrow = (int)data["m_CustomFaceInfo"]["eyebrow"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("eyeliner"))
			{
				eyeliner = (int)data["m_CustomFaceInfo"]["eyeliner"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("lips"))
			{
				lips = (int)data["m_CustomFaceInfo"]["lips"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("color_R"))
			{
				color_R = float.Parse(data["m_CustomFaceInfo"]["color_R"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("color_G"))
			{
				color_G = float.Parse(data["m_CustomFaceInfo"]["color_G"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("color_B"))
			{
				color_B = float.Parse(data["m_CustomFaceInfo"]["color_B"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Eye_Brow"))
			{
				Eye_Brow = (int)data["m_CustomFaceInfo"]["Eye_Brow"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Eye_lris"))
			{
				Eye_lris = (int)data["m_CustomFaceInfo"]["Eye_lris"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Eyeliner"))
			{
				Eyeliner = (int)data["m_CustomFaceInfo"]["Eyeliner"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Eyeshadow"))
			{
				Eyeshadow = (int)data["m_CustomFaceInfo"]["Eyeshadow"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Lips"))
			{
				Lips = (int)data["m_CustomFaceInfo"]["Lips"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("Face"))
			{
				Face = (int)data["m_CustomFaceInfo"]["Face"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooMap"))
			{
				TattooMap = (int)data["m_CustomFaceInfo"]["TattooMap"];
			}
			if (data["m_CustomFaceInfo"].ContainsKey("IrisUVRadius"))
			{
				IrisUVRadius = float.Parse(data["m_CustomFaceInfo"]["IrisUVRadius"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("PupilScale"))
			{
				PupilScale = float.Parse(data["m_CustomFaceInfo"]["PupilScale"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("IrisBrightness"))
			{
				IrisBrightness = float.Parse(data["m_CustomFaceInfo"]["IrisBrightness"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowSizeBias_X"))
			{
				EyebrowSizeBias_X = float.Parse(data["m_CustomFaceInfo"]["EyebrowSizeBias_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowSizeBias_Y"))
			{
				EyebrowSizeBias_Y = float.Parse(data["m_CustomFaceInfo"]["EyebrowSizeBias_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowSizeBias_Z"))
			{
				EyebrowSizeBias_Z = float.Parse(data["m_CustomFaceInfo"]["EyebrowSizeBias_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowSizeBias_W"))
			{
				EyebrowSizeBias_W = float.Parse(data["m_CustomFaceInfo"]["EyebrowSizeBias_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowScaleRotator_X"))
			{
				EyebrowScaleRotator_X = float.Parse(data["m_CustomFaceInfo"]["EyebrowScaleRotator_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowScaleRotator_Y"))
			{
				EyebrowScaleRotator_Y = float.Parse(data["m_CustomFaceInfo"]["EyebrowScaleRotator_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowScaleRotator_Z"))
			{
				EyebrowScaleRotator_Z = float.Parse(data["m_CustomFaceInfo"]["EyebrowScaleRotator_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyelidTopColorTint_W"))
			{
				EyelidTopColorTint_W = float.Parse(data["m_CustomFaceInfo"]["EyelidTopColorTint_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowColorLevel_X"))
			{
				EyebrowColorLevel_X = float.Parse(data["m_CustomFaceInfo"]["EyebrowColorLevel_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyebrowColorLevel_Y"))
			{
				EyebrowColorLevel_Y = float.Parse(data["m_CustomFaceInfo"]["EyebrowColorLevel_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyelinerSizeBias_X"))
			{
				EyelinerSizeBias_X = float.Parse(data["m_CustomFaceInfo"]["EyelinerSizeBias_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyelinerSizeBias_Y"))
			{
				EyelinerSizeBias_Y = float.Parse(data["m_CustomFaceInfo"]["EyelinerSizeBias_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyelinerSizeBias_Z"))
			{
				EyelinerSizeBias_Z = float.Parse(data["m_CustomFaceInfo"]["EyelinerSizeBias_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyelinerSizeBias_W"))
			{
				EyelinerSizeBias_W = float.Parse(data["m_CustomFaceInfo"]["EyelinerSizeBias_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowSizeBias_X"))
			{
				EyeshadowSizeBias_X = float.Parse(data["m_CustomFaceInfo"]["EyeshadowSizeBias_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowSizeBias_Y"))
			{
				EyeshadowSizeBias_Y = float.Parse(data["m_CustomFaceInfo"]["EyeshadowSizeBias_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowSizeBias_Z"))
			{
				EyeshadowSizeBias_Z = float.Parse(data["m_CustomFaceInfo"]["EyeshadowSizeBias_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowSizeBias_W"))
			{
				EyeshadowSizeBias_W = float.Parse(data["m_CustomFaceInfo"]["EyeshadowSizeBias_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowColorTint_X"))
			{
				EyeshadowColorTint_X = float.Parse(data["m_CustomFaceInfo"]["EyeshadowColorTint_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowColorTint_Y"))
			{
				EyeshadowColorTint_Y = float.Parse(data["m_CustomFaceInfo"]["EyeshadowColorTint_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowColorTint_Z"))
			{
				EyeshadowColorTint_Z = float.Parse(data["m_CustomFaceInfo"]["EyeshadowColorTint_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("EyeshadowColorTint_W"))
			{
				EyeshadowColorTint_W = float.Parse(data["m_CustomFaceInfo"]["EyeshadowColorTint_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsSizeBias_X"))
			{
				LipsSizeBias_X = float.Parse(data["m_CustomFaceInfo"]["LipsSizeBias_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsSizeBias_Y"))
			{
				LipsSizeBias_Y = float.Parse(data["m_CustomFaceInfo"]["LipsSizeBias_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsSizeBias_Z"))
			{
				LipsSizeBias_Z = float.Parse(data["m_CustomFaceInfo"]["LipsSizeBias_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsSizeBias_W"))
			{
				LipsSizeBias_W = float.Parse(data["m_CustomFaceInfo"]["LipsSizeBias_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsColorTint_X"))
			{
				LipsColorTint_X = float.Parse(data["m_CustomFaceInfo"]["LipsColorTint_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsColorTint_Y"))
			{
				LipsColorTint_Y = float.Parse(data["m_CustomFaceInfo"]["LipsColorTint_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsColorTint_Z"))
			{
				LipsColorTint_Z = float.Parse(data["m_CustomFaceInfo"]["LipsColorTint_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LipsColorTint_W"))
			{
				LipsColorTint_W = float.Parse(data["m_CustomFaceInfo"]["LipsColorTint_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooScaleRotator_X"))
			{
				TattooScaleRotator_X = float.Parse(data["m_CustomFaceInfo"]["TattooScaleRotator_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooScaleRotator_Y"))
			{
				TattooScaleRotator_Y = float.Parse(data["m_CustomFaceInfo"]["TattooScaleRotator_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooScaleRotator_Z"))
			{
				TattooScaleRotator_Z = float.Parse(data["m_CustomFaceInfo"]["TattooScaleRotator_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooSizeBias_X"))
			{
				TattooSizeBias_X = float.Parse(data["m_CustomFaceInfo"]["TattooSizeBias_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooSizeBias_Y"))
			{
				TattooSizeBias_Y = float.Parse(data["m_CustomFaceInfo"]["TattooSizeBias_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooSizeBias_Z"))
			{
				TattooSizeBias_Z = float.Parse(data["m_CustomFaceInfo"]["TattooSizeBias_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooSizeBias_W"))
			{
				TattooSizeBias_W = float.Parse(data["m_CustomFaceInfo"]["TattooSizeBias_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooColorTint_X"))
			{
				TattooColorTint_X = float.Parse(data["m_CustomFaceInfo"]["TattooColorTint_X"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooColorTint_Y"))
			{
				TattooColorTint_Y = float.Parse(data["m_CustomFaceInfo"]["TattooColorTint_Y"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooColorTint_Z"))
			{
				TattooColorTint_Z = float.Parse(data["m_CustomFaceInfo"]["TattooColorTint_Z"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("TattooColorTint_W"))
			{
				TattooColorTint_W = float.Parse(data["m_CustomFaceInfo"]["TattooColorTint_W"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("MainColor_R"))
			{
				MainColor_R = float.Parse(data["m_CustomFaceInfo"]["MainColor_R"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("MainColor_G"))
			{
				MainColor_G = float.Parse(data["m_CustomFaceInfo"]["MainColor_G"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("MainColor_B"))
			{
				MainColor_B = float.Parse(data["m_CustomFaceInfo"]["MainColor_B"].ToString());
			}
			if (data["m_CustomFaceInfo"].ContainsKey("LobeMix"))
			{
				LobeMix = float.Parse(data["m_CustomFaceInfo"]["LobeMix"].ToString());
			}
		}
	}
}
