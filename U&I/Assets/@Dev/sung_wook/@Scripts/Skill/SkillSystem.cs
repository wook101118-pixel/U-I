using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillSystem : MonoBehaviour
{
	[Serializable]
	private struct SkillSlot
	{
		public	Skill					skill;
		public	InputActionReference	action;
	}

	[SerializeField]
	private	SkillSlot[]	slots;

	private	Action<InputAction.CallbackContext>[]	handlers;

	private void OnEnable()
	{
		if ( slots == null )
		{
			return;
		}

		handlers = new Action<InputAction.CallbackContext>[slots.Length];

		for ( int i = 0; i < slots.Length; ++ i )
		{
			InputAction action	= slots[i].action != null ? slots[i].action.action : null;
			Skill		skill	= slots[i].skill; 
			
			if ( action == null || skill == null )
			{
				continue;
			}

			handlers[i]		 = _ => skill.UseSkill();
			action.performed += handlers[i];
			action.Enable();
		}
	}

	private void OnDisable()
	{
		if ( slots == null || handlers == null ) return;

		for ( int i = 0; i < slots.Length && i < handlers.Length; ++ i )
		{
			InputAction action = slots[i].action != null ? slots[i].action.action : null;
			if ( action != null && handlers[i] != null ) action.performed -= handlers[i];
		}

		handlers = null;
	}

	public string GetKeyDisplay(int index)
	{
		if ( slots == null || index < 0 || index >= slots.Length || slots[index].action == null ) return string.Empty;

		InputAction action = slots[index].action.action;
		return action != null ? action.GetBindingDisplayString() : string.Empty;
	}
}

