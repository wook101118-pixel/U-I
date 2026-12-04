using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Skill : MonoBehaviour, IPointerClickHandler
{
	[SerializeField]
	private	SkillType		skillType;
	[SerializeField]
	private	string			skillName;
	[SerializeField]
	private	float			maxCooldownTime;
	[SerializeField]
	private	TextMeshProUGUI	textSkillData;
	[SerializeField]
	private	TextMeshProUGUI	textCooldownTime;
	[SerializeField]
	private	Image			imageCooldownTime;
	[SerializeField]
	private	TextMeshProUGUI	textCharges;

	private	float			currentCooldownTime;
	private	bool			isCooldown;
	private	CanvasGroup		canvasGroup;
	private	LayoutElement	layoutElement;
	private	bool			isShown = true;
	private	bool			wasCooling;

	public	SkillType		Type => skillType;

	private void Awake()
	{
		SetCooldownIs(false);
		
		if ( textCharges != null )
		{
			textCharges.enabled = false;
		}
		
		canvasGroup		= GetComponent<CanvasGroup>();
		layoutElement	= GetComponent<LayoutElement>();
	}

	private void Update()
	{
		SetShown(SkillFileBinding.IsEnabled(skillType));

		if ( !TryGetAbility(out var ability) )
		{
			return;
		}

		ShowAbilityState(ability);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if ( eventData.button != PointerEventData.InputButton.Left ) return;

		UseSkill();
	}

	public void UseSkill()
	{
		if ( !SkillFileBinding.IsEnabled(skillType) ) return;

		if ( TryGetAbility(out var ability) )
		{
			UseAbility(ability);
			return;
		}

		if ( isCooldown == true )
		{
			SetSkillData($"[{skillName}] Cooldown Time : {currentCooldownTime:F1}");
			return;
		}

		SetSkillData($"Use Skill : {skillName}");

		StartCoroutine(nameof(OnCooldownTime), maxCooldownTime);
	}

	private bool TryGetAbility(out ISkillAbility ability)
	{
		ability = null;
		return skillType != SkillType.None && SkillAbilities.TryGet(skillType, out ability);
	}

	private void UseAbility(ISkillAbility ability)
	{
		if ( ability.TryUse() )
		{
			SetSkillData($"Use Skill : {skillName}");
		}
		else if ( ability.CooldownRemaining > 0f )
		{
			SetSkillData($"[{skillName}] Cooldown Time : {ability.CooldownRemaining:F1}");
			SoundManager.Instance.PlaySFX((int)SfxId.SkillDenied);
		}
		else if ( ability.MaxCharges >= 0 && ability.Charges <= 0 )
		{
			SetSkillData($"[{skillName}] No Charges");
		}
		else
		{
			SetSkillData($"[{skillName}] Can't Use Now");
		}
	}

	private void ShowAbilityState(ISkillAbility ability)
	{
		float remaining	= ability.CooldownRemaining;
		float duration	= ability.CooldownDuration;
		bool  noCharges	= ability.MaxCharges >= 0 && ability.Charges <= 0;
		bool  cooling	= remaining > 0f && duration > 0f;

		if ( wasCooling && !cooling && isShown ) SoundManager.Instance.PlaySFX((int)SfxId.CooldownReady);

		wasCooling = cooling;

		if ( imageCooldownTime != null )
		{
			imageCooldownTime.enabled	 = cooling || noCharges;
			imageCooldownTime.fillAmount = noCharges ? 1f : (cooling ? remaining / duration : 0f);
		}

		if ( textCooldownTime != null )
		{
			textCooldownTime.enabled = cooling;
			if ( cooling ) textCooldownTime.text = remaining.ToString("F1");
		}

		if ( textCharges != null )
		{
			textCharges.enabled = ability.MaxCharges >= 0;
			if ( textCharges.enabled ) textCharges.text = ability.Charges.ToString();
		}
	}

	private void SetShown(bool shown)
	{
		if ( shown == isShown ) return;

		isShown = shown;

		if ( canvasGroup != null )
		{
			canvasGroup.alpha			= shown ? 1f : 0f;
			canvasGroup.interactable	= shown;
			canvasGroup.blocksRaycasts	= shown;
		}

		if ( layoutElement != null ) layoutElement.ignoreLayout = !shown;
	}

	private void SetSkillData(string message)
	{
		if ( textSkillData != null ) textSkillData.text = message;
	}

	private IEnumerator OnCooldownTime(float maxCooldownTime)
	{
		currentCooldownTime = maxCooldownTime;

		SetCooldownIs(true);

		while ( currentCooldownTime > 0 )
		{
			currentCooldownTime -= Time.deltaTime;
			imageCooldownTime.fillAmount = currentCooldownTime / maxCooldownTime;
			textCooldownTime.text = currentCooldownTime.ToString("F1");

			yield return null;
		}

		SetCooldownIs(false);
	}

	private void SetCooldownIs(bool boolean)
	{
		isCooldown = boolean;
		if ( textCooldownTime != null )  textCooldownTime.enabled  = boolean;
		if ( imageCooldownTime != null ) imageCooldownTime.enabled = boolean;
	}
}
