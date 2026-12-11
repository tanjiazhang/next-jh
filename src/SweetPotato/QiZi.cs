using System.Collections;
using UnityEngine;

namespace SweetPotato;

public class QiZi : MonoBehaviour
{
	public bool isDoingAction;

	private Transform originParent;

	private Vector3 originPos;

	private Quaternion originRotate;

	private void Awake()
	{
		originParent = base.transform.parent;
		originPos = base.transform.position;
		originRotate = base.transform.rotation;
	}

	public void NaQi()
	{
		if (!(PlayerController.Instance == null) && !isDoingAction)
		{
			isDoingAction = true;
			StartCoroutine(NaQiIE());
		}
	}

	private IEnumerator NaQiIE()
	{
		PlayerController.Instance.m_CanCastSpell = false;
		Vector3 des = base.transform.position + base.transform.forward * 0.5f;
		PlayerController.Instance.AutoFindWay(des, 0.01f, 1f, delegate
		{
			Vector3 vector = base.transform.position - PlayerController.Instance.transform.position;
			vector.y = 0f;
			PlayerController.Instance.transform.rotation = Quaternion.LookRotation(vector.normalized);
		}, STATE_ID.ACTION_STATE_WALK);
		yield return new WaitForSecondsRealtime(0.5f);
		while (PlayerController.Instance.m_MoveComponent.ispathfinding)
		{
			yield return null;
		}
		PlayerController.Instance.m_AnimationComponent.PlayAnim("qiyu_qiju_naqi");
		yield return null;
		yield return null;
		while (!PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("qiyu_qiju_naqi", 0.375f))
		{
			yield return null;
		}
		Transform parent = Tools.FindChildRecursive(PlayerController.Instance.transform, "Bip001 Spine");
		base.transform.SetParent(parent);
		base.transform.localPosition = new Vector3(0f, 0.579f, 0f);
		base.transform.localRotation = Quaternion.Euler(0f, 0f, 100f);
		yield return null;
		PlayerController.Instance.m_HoldQiZi = this;
		PlayerController.Instance.m_PlayerStateComponent.m_isQiju = true;
		isDoingAction = false;
	}

	public void FangXia()
	{
		if (!(PlayerController.Instance == null) && !isDoingAction)
		{
			isDoingAction = true;
			StartCoroutine(FangXiaIE());
		}
	}

	private IEnumerator FangXiaIE()
	{
		PlayerController.Instance.m_AnimationComponent.PlayAnim("qiyu_qiju_fangxia");
		yield return null;
		yield return null;
		yield return null;
		while (!PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("qiyu_qiju_fangxia", 0.625f))
		{
			yield return null;
		}
		base.transform.SetParent(originParent);
		base.transform.position = PlayerController.Instance.Position;
		base.transform.rotation = originRotate;
		PlayerController.Instance.m_HoldQiZi = null;
		PlayerController.Instance.m_PlayerStateComponent.m_isQiju = false;
		isDoingAction = false;
		PlayerController.Instance.m_CanCastSpell = true;
	}

	public void ResetPos()
	{
		base.transform.SetParent(originParent);
		base.transform.position = originPos;
		base.transform.rotation = originRotate;
	}
}
