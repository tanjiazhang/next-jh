using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class HorseController : UnitController
{
	public UnitController m_Owner;

	public bool m_IsFollowNpc;

	public int m_HorseId;

	public float m_HorseSpeed;

	public AssetObjectRef assetObjectRef;

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (assetObjectRef != null)
		{
			assetObjectRef.Del();
			assetObjectRef = null;
		}
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		m_AnimationComponent = Tools.ExtAddComp<AnimationComponent>(base.gameObject);
		m_AnimationComponent.m_UnitController = this;
		m_AnimationComponent.ReInit();
		m_MoveComponent = new MoveComponent(this);
		InitCharacterController();
		m_CharacterController.slopeLimit = 60f;
		m_CharacterController.stepOffset = 0.1f;
		m_CharacterController.skinWidth = 0.03f;
		m_CharacterController.minMoveDistance = 0f;
		m_CharacterController.center = new Vector3(0f, 0.53f, 0f);
		m_CharacterController.radius = 0.25f;
		m_CharacterController.height = 1f;
		if (ItemMaPrototype.mTemplateListByType.TryGetValue(3, out var value))
		{
			ItemMaPrototype itemMaPrototype = value.Where((ItemMaPrototype e) => e.value1 == m_HorseId).FirstOrDefault();
			if (itemMaPrototype != null && itemMaPrototype.value2 != 0)
			{
				m_HorseSpeed = itemMaPrototype.value2;
			}
		}
	}

	public override void ManagedUpdate()
	{
		m_MoveComponent?.Update();
	}
}
