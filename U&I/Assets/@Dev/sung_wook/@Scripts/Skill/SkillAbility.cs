using System.Collections.Generic;
using UnityEngine;

public enum SkillType
{
	None,
	Dash,
	Linker,
	Gravity,
	Copy
}


public interface ISkillAbility
{
	SkillType	Type				{ get; }
	bool		CanUse				{ get; }
	float		CooldownRemaining	{ get; }
	float		CooldownDuration	{ get; }
	int			Charges				{ get; }
	int			MaxCharges			{ get; }
	bool		TryUse();
}

public static class SkillAbilities
{
	private static readonly Dictionary<SkillType, ISkillAbility> AbilitiesDictionar = new();
	

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		AbilitiesDictionar.Clear();
	}

	public static void Register(ISkillAbility ability)
	{
		if ( ability == null || ability.Type == SkillType.None )
		{
			return;
		}

		AbilitiesDictionar[ability.Type] = ability;
	}

	public static void Unregister(ISkillAbility ability)
	{
		if ( ability == null ) return;

		if ( AbilitiesDictionar.TryGetValue(ability.Type, out var current) && current == ability )
		{
			AbilitiesDictionar.Remove(ability.Type);
		}
	}

	public static bool TryGet(SkillType type, out ISkillAbility ability)
	{
		return AbilitiesDictionar.TryGetValue(type, out ability) && ability != null;
	}
}
