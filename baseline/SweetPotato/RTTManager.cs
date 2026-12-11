using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace SweetPotato;

public class RTTManager : MonoBehaviour
{
	public static RTTManager Instance;

	private bool m_bShowHead;

	private List<Form> curDrawFormList = new List<Form>();

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void RemoveForm(Form form)
	{
		if (curDrawFormList.Contains(form))
		{
			curDrawFormList.Remove(form);
		}
	}

	private void ResetAllRTTLayers()
	{
		Transform transform = null;
		if (AppGame.Instance != null)
		{
			transform = AppGame.Instance._RTTObjectRoot.transform;
		}
		if (transform == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.name.StartsWith("RTT_"))
			{
				child.localPosition = new Vector3(0f, -1000f - (float)num * 20f, 0f);
				num++;
			}
		}
	}

	private int GetIndexByRTTObj(GameObject obj, ref Form curObjForm)
	{
		int result = -1;
		Transform[] componentsInParent = obj.GetComponentsInParent<Transform>();
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (!componentsInParent[i].gameObject.name.StartsWith("RTT_"))
			{
				continue;
			}
			int num = int.Parse(componentsInParent[i].gameObject.name.Split('_')[1]);
			foreach (Form curDrawForm in curDrawFormList)
			{
				foreach (KeyValuePair<int, int> item in curDrawForm.chacheIndexModelId)
				{
					if (item.Value == num)
					{
						result = item.Key;
						curObjForm = curDrawForm;
						return result;
					}
				}
			}
		}
		return result;
	}

	public void DrawImage(Form form, RawImage image, int modelId, int index = 0, bool bShowHead = false)
	{
		if (!curDrawFormList.Contains(form))
		{
			curDrawFormList.Add(form);
		}
		if (!form.chacheIndexModelId.ContainsKey(index))
		{
			form.chacheIndexModelId.Add(index, modelId);
		}
		else
		{
			form.chacheIndexModelId[index] = modelId;
		}
		if (form.npcModelObj[index] != null)
		{
			form.npcModelObj[index].SetActive(value: false);
			Object.Destroy(form.npcModelObj[index]);
			form.npcModelObj[index] = null;
		}
		form.GetRawImage(ref image, index);
		if (modelId == 0)
		{
			NpcChatView npcChatView = form as NpcChatView;
			if (npcChatView != null)
			{
				RawImage rawImage = image.transform.FindChildCustom<RawImage>("Icon");
				rawImage.texture = npcChatView.manIcon[0];
				rawImage.SetNativeSize();
			}
			DrawPlayer(form, image, modelId, index, bShowHead);
		}
		else
		{
			NpcChatView npcChatView2 = form as NpcChatView;
			if (npcChatView2 != null)
			{
				RawImage rawImage2 = image.transform.FindChildCustom<RawImage>("Icon");
				rawImage2.texture = npcChatView2.BSIcon[0];
				rawImage2.SetNativeSize();
			}
			DrawNpc(form, image, modelId, index, bShowHead);
		}
	}

	public void DrawImage(Form form, RawImage image, string modelpath, int index = 0, bool bShowHead = false)
	{
		int result = -1;
		string[] array = modelpath.Split('_');
		if (array.Length >= 3)
		{
			int.TryParse(array[0], out result);
		}
		if (result != -1)
		{
			if (!curDrawFormList.Contains(form))
			{
				curDrawFormList.Add(form);
			}
			if (!form.chacheIndexModelId.ContainsKey(index))
			{
				form.chacheIndexModelId.Add(index, result);
			}
			else
			{
				form.chacheIndexModelId[index] = result;
			}
			if (form.npcModelObj[index] != null)
			{
				form.npcModelObj[index].SetActive(value: false);
				Object.Destroy(form.npcModelObj[index]);
				form.npcModelObj[index] = null;
			}
			form.GetRawImage(ref image, index);
			m_bShowHead = bShowHead;
			form.npcModelObj[index] = DrawNpcModel(result, image, index, "Creature/" + modelpath, LoadFinishedNpc);
			form.npcModelObj[index].SetActive(value: true);
		}
	}

	private void AddLight(GameObject obj, bool bSetPos = true)
	{
		if (!(obj.GetComponentInChildren<CapsuleCollider>() == null))
		{
			new GameObject().transform.parent = obj.transform;
		}
	}

	private void DrawPlayer(Form form, RawImage image, int modelId, int index, bool bShowHead = false)
	{
		if (index < 0 || index > form.npcModelObj.Length)
		{
			DebugManager.ExDebugLogErrorFormat("index is invalid,index:{0},npcModelObj.Length:{1}", index, form.npcModelObj.Length);
			return;
		}
		m_bShowHead = bShowHead;
		if (form.npcModelObj[index] != null)
		{
			form.npcModelObj[index].SetActive(value: false);
		}
		form.npcModelObj[index] = DrawPlayerModel(image, modelId, index);
		GameObject gameObject = form.npcModelObj[index].transform.GetChild(0).gameObject;
		Tools.ExtDestroyComp<CharacterController>(gameObject);
		Tools.ExtDestroyComp<CapsuleCollider>(gameObject);
		Tools.ExtDestroyComp<NavMeshAgent>(gameObject);
		form.m_FashionComponent[index] = gameObject.AddComponent<FashionComponent>();
		image.gameObject.SetActive(value: true);
		form.m_FashionComponent[index].SetBody((uint)WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId, LoadPlayerWeaponComplete);
	}

	private GameObject DrawPlayerModel(RawImage modeltex, int modelId, int index)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "RTT_" + modelId;
		if (AppGame.Instance != null && AppGame.Instance._RTTObjectRoot != null)
		{
			gameObject.transform.parent = AppGame.Instance._RTTObjectRoot.transform;
		}
		GameObject gameObject2 = GameObject.Find("Directional Light");
		if (gameObject2 != null)
		{
			Vector3 eulerAngles = gameObject2.transform.eulerAngles + new Vector3(0f, 180f, 0f);
			eulerAngles.x = 0f;
			eulerAngles.z = 0f;
			gameObject.transform.eulerAngles = eulerAngles;
		}
		ResetAllRTTLayers();
		GameObject obj = Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/Player_me.prefab"));
		obj.name = "Target";
		obj.transform.parent = gameObject.transform;
		obj.transform.localPosition = Vector3.forward * 9f;
		obj.transform.localRotation = Quaternion.identity;
		GameObject obj2 = new GameObject();
		obj2.name = "ModelCamera";
		obj2.transform.parent = gameObject.transform;
		obj2.transform.localPosition = Vector3.zero;
		obj2.transform.localRotation = Quaternion.identity;
		obj2.AddComponent<Camera>();
		obj2.GetComponent<Camera>().aspect = modeltex.texture.width / modeltex.texture.height;
		obj2.GetComponent<Camera>().targetTexture = (RenderTexture)modeltex.texture;
		obj2.GetComponent<Camera>().targetTexture.MarkRestoreExpected();
		obj2.GetComponent<Camera>().backgroundColor = Color.clear;
		obj2.GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
		obj2.GetComponent<Camera>().cullingMask = 1 << LayerManager.layerCharactor;
		obj2.GetComponent<Camera>().targetDisplay = 3;
		obj2.GetComponent<Camera>().fieldOfView = 1f;
		return gameObject;
	}

	private void LoadPlayerWeaponComplete(GameObject obj)
	{
		UnityHelper.SetGameObjectLayer(obj, LayerManager.layerCharactor);
		Form curObjForm = null;
		GetIndexByRTTObj(obj, ref curObjForm);
		if (!(curObjForm == null))
		{
			AddLight(obj);
			LoadFinishedDrawModel.SetCamarea(obj);
			curObjForm.DrawLoadPlayerWeaponFinished(obj);
			SetCamera(obj);
		}
	}

	private void SetCamera(GameObject go)
	{
		GameObject gameobjectByName = Tools.GetGameobjectByName(go.transform.parent.parent, "ModelCamera");
		if (m_bShowHead)
		{
			GameObject gameobjectByName2 = Tools.GetGameobjectByName(go.transform, "Top_n");
			if (gameobjectByName2 != null && gameobjectByName != null)
			{
				gameobjectByName.transform.parent = gameobjectByName2.transform;
				gameobjectByName.transform.localPosition = new Vector3(-1f, 0f, -0.43f);
			}
		}
	}

	private void DrawNpc(Form form, RawImage image, int moduleId, int index, bool bShowHead = false)
	{
		if (!(form == null))
		{
			if (index < 0 || index >= form.npcModelObj.Length)
			{
				DebugManager.ExDebugLogErrorFormat("DrawNpc index is invalid,index:{0},npcModelObj.Length:{1}", index, form.npcModelObj.Length);
			}
			else
			{
				m_bShowHead = bShowHead;
				string modelpath = "Creature/" + ResoureNode.GetPathById(moduleId);
				form.npcModelObj[index] = DrawNpcModel(moduleId, image, index, modelpath, LoadFinishedNpc);
				form.npcModelObj[index].SetActive(value: true);
			}
		}
	}

	private GameObject DrawNpcModel(int moduleId, RawImage modeltex, int index, string modelpath, LoadFinishedProcessor.LoadFinishedCallback loadFinished = null, int cameraIndex = -1)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "RTT_" + moduleId;
		if (AppGame.Instance != null && AppGame.Instance._RTTObjectRoot != null)
		{
			gameObject.transform.parent = AppGame.Instance._RTTObjectRoot.transform;
		}
		GameObject gameObject2 = GameObject.Find("Directional Light");
		if (gameObject2 != null)
		{
			Vector3 eulerAngles = gameObject2.transform.eulerAngles + new Vector3(0f, 180f, 0f);
			eulerAngles.x = 0f;
			eulerAngles.z = 0f;
			gameObject.transform.eulerAngles = eulerAngles;
		}
		ResetAllRTTLayers();
		GameObject gameObject3 = null;
		gameObject3 = new GameObject();
		gameObject3.name = "Target";
		gameObject3.transform.parent = gameObject.transform;
		gameObject3.transform.localPosition = Vector3.forward * 9f;
		gameObject3.transform.localRotation = Quaternion.identity;
		gameObject3.transform.localScale = Vector3.one;
		GameObject obj = new GameObject();
		obj.name = "ModelCamera";
		obj.transform.parent = gameObject.transform;
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		Camera camera = obj.AddComponent<Camera>();
		camera.enabled = false;
		camera.aspect = modeltex.texture.width / modeltex.texture.height;
		camera.targetTexture = (RenderTexture)modeltex.texture;
		camera.targetTexture.MarkRestoreExpected();
		camera.backgroundColor = Color.clear;
		camera.clearFlags = CameraClearFlags.Color;
		camera.targetDisplay = 3;
		LoadFinishedDrawModel callBack = new LoadFinishedDrawModel(gameObject3, modeltex, loadFinished, cameraIndex);
		ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/" + modelpath, callBack);
		camera.enabled = true;
		return gameObject;
	}

	private void LoadFinishedNpc(Object obj, LoadFinishedProcessor _params)
	{
		GameObject gameObject = obj as GameObject;
		Form curObjForm = null;
		GetIndexByRTTObj(gameObject, ref curObjForm);
		if (!(curObjForm == null))
		{
			AddLight(gameObject, _params.bSetPos);
			curObjForm.DrawLoadNpcFinished(gameObject);
			SetCamera(gameObject);
		}
	}

	public void DrawGridMap(Form form, NpcEntity npcEntity, RawImage image, int index = 0)
	{
		if (index < 0 || index > form.npcModelObj.Length)
		{
			DebugManager.ExDebugLogErrorFormat("index is invalid,index:{0},npcModelObj.Length:{1}", index, form.npcModelObj.Length);
		}
		else if (form.npcModelObj[index] != null)
		{
			image.gameObject.SetActive(value: true);
		}
		else
		{
			form.npcModelObj[index] = DrawGridMapModel(npcEntity, image);
			image.gameObject.SetActive(value: true);
		}
	}

	private GameObject DrawGridMapModel(NpcEntity npcEntity, RawImage modeltex)
	{
		GameObject rTT_ = LearnViewNew.Instance.RTT_0;
		ResetAllRTTLayers();
		GameObject obj = new GameObject();
		obj.name = "ModelCamera";
		obj.transform.parent = LearnViewNew.Instance.grid.transform;
		obj.transform.localPosition = new Vector3(0f, 0f, -32f);
		obj.transform.localRotation = Quaternion.identity;
		obj.AddComponent<Camera>();
		obj.GetComponent<Camera>().aspect = modeltex.texture.width / modeltex.texture.height;
		obj.GetComponent<Camera>().targetTexture = (RenderTexture)modeltex.texture;
		obj.GetComponent<Camera>().targetTexture.MarkRestoreExpected();
		obj.GetComponent<Camera>().backgroundColor = Color.clear;
		obj.GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
		obj.GetComponent<Camera>().cullingMask = 1 << LayerManager.layerCharactor;
		obj.GetComponent<Camera>().targetDisplay = 3;
		obj.GetComponent<Camera>().fieldOfView = 40f;
		Tools.ExtAddComp<GridMapRTTCamera>(obj.GetComponent<Camera>().gameObject);
		UnityHelper.SetGameObjectLayer(rTT_, LayerManager.layerCharactor);
		return rTT_;
	}
}
