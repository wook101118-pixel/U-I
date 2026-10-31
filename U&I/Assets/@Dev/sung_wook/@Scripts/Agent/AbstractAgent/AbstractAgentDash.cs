using System.Collections;
using sung_wook;
using UnityEngine;

public abstract class AbstractAgentDash : MonoBehaviour
{
    public bool      canDesh { get; protected set;} = true;
    public bool      isDashing { get; protected set; }  = false;
    [field: SerializeField]
    public float     dashingPower { get; protected set;} = 25f; // 원래: 0.2f
    [field: SerializeField]
    public float     dashingTime { get; protected set;} = 0.12f; // 원래: 0.2f
    [field: SerializeField]
    public float     dashingCooldown { get; protected set;} = 0.2f;
    [SerializeField, Min(0f)] // 추가: 원래 코드 없음
    protected float dashEndSlowdownTime = 0.04f; // 추가: 원래 코드 없음 — 전체 대쉬 시간에 포함되는 감속 구간
    [SerializeField]
    protected int    maxDashCount = 3;
    
    protected int    currentDashCount;
    public int       CurrentDashCount
    {
        get => currentDashCount;
        set
        {
            currentDashCount = Mathf.Clamp(value, 0, maxDashCount);
        }
    }

    protected TrailRenderer trailRenderer;
    protected AbstractAgentMovement agentMovement;

    protected virtual void Awake()
    {
        trailRenderer = GetComponent<TrailRenderer>();
        agentMovement = GetComponentInParent<AbstractAgentMovement>();
    }

    public void StartDash()
    {
        if (CurrentDashCount > 0 && canDesh)
        {
            StartCoroutine(nameof(Dash));
        }
    }

    private void DecreaseDashCount()
    {
        CurrentDashCount--;
    }
    
    public void SetMaxDashCount()
    {
        CurrentDashCount = maxDashCount;
    }
    
    protected virtual IEnumerator Dash()
    {
        DecreaseDashCount();
        canDesh = false;
        isDashing = true;
        float originalGravity = agentMovement.Rigid2D.gravityScale;
        agentMovement.Rigid2D.gravityScale = 0;
        float dashSpeed = agentMovement.FacingDirection * dashingPower; // 추가: 원래 코드 없음 — 시작 방향 고정
        agentMovement.Rigid2D.linearVelocity = new Vector2(dashSpeed, 0f); // 원래: agentMovement.Rigid2D.linearVelocity = new Vector2(transform.localScale.x * dashingPower, 0f);
        trailRenderer.emitting = true;
        
        float duration = Mathf.Max(0f, dashingTime); // 추가: 원래 코드 없음
        float slowdownDuration = Mathf.Clamp(dashEndSlowdownTime, 0f, duration); // 추가: 원래 코드 없음
        float cruiseDuration = duration - slowdownDuration; // 추가: 원래 코드 없음
        if (cruiseDuration > 0f) // 추가: 원래 코드 없음
        {
            yield return new WaitForSeconds(cruiseDuration); // 원래: yield return new WaitForSeconds(dashingTime);
        }

        float slowdownStartSpeed = agentMovement.Rigid2D.linearVelocityX; // 추가: 원래 코드 없음 — 충돌 후라면 실제 속도에서 전환
        float elapsed = 0f; // 추가: 원래 코드 없음
        while (elapsed < slowdownDuration) // 추가: 원래 코드 없음
        {
            yield return new WaitForFixedUpdate(); // 추가: 원래 코드 없음 — 물리 프레임에 맞춰 감속
            elapsed += Time.fixedDeltaTime; // 추가: 원래 코드 없음
            float t = Mathf.Clamp01(elapsed / slowdownDuration); // 추가: 원래 코드 없음
            float blend = Mathf.SmoothStep(0f, 1f, t); // 추가: 원래 코드 없음 — 시작과 끝을 부드럽게 연결
            agentMovement.Rigid2D.linearVelocityX = Mathf.Lerp(slowdownStartSpeed, agentMovement.TargetHorizontalSpeed, blend); // 추가: 원래 코드 없음
        }
        agentMovement.Rigid2D.linearVelocityX = agentMovement.TargetHorizontalSpeed; // 추가: 원래 코드 없음 — 일반 이동과 동일한 속도로 인계
        
        trailRenderer.emitting = false;
        agentMovement.Rigid2D.gravityScale = originalGravity;
        isDashing = false;
        
        yield return new WaitForSeconds(dashingCooldown);
        
        canDesh = true;
    }
}
