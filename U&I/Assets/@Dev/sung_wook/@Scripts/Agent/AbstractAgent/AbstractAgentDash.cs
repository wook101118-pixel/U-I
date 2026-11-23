using sung_wook;
using UnityEngine;

public abstract class AbstractAgentDash : MonoBehaviour
{
    public bool                      isDashing      { get; protected set; } = false;
    [field: SerializeField]
    public float                     dashingPower    { get; protected set;}  = 25f; 
    [field: SerializeField]
    public float                     dashingTime     { get; protected set;}  = 0.12f; 
    [field: SerializeField]
    public float                     dashingCooldown { get; protected set;}  = 0.2f;
    [SerializeField] 
    protected float                  dashEndSlowdownTime                     = 0.04f; 
    [SerializeField]
    protected int                    maxDashCount                            = 3;
    
    protected int                    currentDashCount;
    public int                       CurrentDashCount
    {
        get => currentDashCount;
        set
        {
            currentDashCount = Mathf.Clamp(value, 0, maxDashCount);
        }
    }

    // protected TrailRenderer          trailRenderer;
    protected AbstractAgentMovement  agentMovement;
    private Rigidbody2D              rigid2D;

    private float                    cooldownRemaining;
    public float                     CooldownRemaining => cooldownRemaining;
    
    private float                    elapsed;
    private float                    duration;
    private float                    slowdownDuration;

    private float                    dashSpeed;
    private float                    slowdownStartSpeed;

    private bool                     slowdownStarted;
    private bool                     gravitySaved;

    protected virtual void Awake()
    {
        //trailRenderer = GetComponent<TrailRenderer>();
        agentMovement = GetComponentInParent<AbstractAgentMovement>();
        rigid2D       = GetComponentInParent<Rigidbody2D>();
        
        // trailRenderer.emitting = false;
        //trailRenderer.Clear();
        SetMaxDashCount();
    }
    
    protected virtual void OnDisable()
    {
        CancelDash();
    }
    public void StartDash()
    {
        if (isDashing || cooldownRemaining > 0f || CurrentDashCount <= 0)
        {
            return;
        }

        CurrentDashCount--;
        
        elapsed = 0f;
        duration = Mathf.Max(Time.fixedDeltaTime, dashingTime);
        slowdownDuration = Mathf.Clamp(dashEndSlowdownTime, 0f, duration);
        slowdownStarted = false;
        
        dashSpeed = agentMovement.FacingDirection * dashingPower;
        
        gravitySaved = true;
        
        isDashing = true;
        rigid2D.gravityScale = 0f;
        rigid2D.linearVelocity = new Vector2(dashSpeed, 0f);
        
        // trailRenderer.Clear();
        // trailRenderer.emitting = true;
    }

    public void TickPhysics(float dt)
    {
        if (!isActiveAndEnabled || dt <= 0f) return;
        if (!isDashing)
        {
            cooldownRemaining = Mathf.Max(0f, cooldownRemaining - dt);
            return;
        }
        if (elapsed >= duration || Mathf.Approximately(elapsed, duration))
        {
            FinishDash(false);
            return;
        }
        float cruise = duration - slowdownDuration;
        float speed = dashSpeed;
        if (slowdownDuration > 0f && elapsed >= cruise)
        {
            if (!slowdownStarted)
            {
                slowdownStarted = true;
                slowdownStartSpeed = rigid2D.linearVelocityX;
            }
            float t = Mathf.Clamp01((elapsed - cruise) / slowdownDuration);
            speed = Mathf.Lerp(slowdownStartSpeed,
                agentMovement.TargetHorizontalSpeed,
                Mathf.SmoothStep(0f, 1f, t));
        }
        rigid2D.linearVelocity = new Vector2(speed, 0f);
        elapsed += dt;
    }
    
    private void FinishDash(bool interrupted)
    {
        if (!isDashing && !gravitySaved)
        {
            return;
        }
        
        if (gravitySaved && rigid2D)
        {
            agentMovement.RestoreGravity();
        }
        
        gravitySaved = false;
        isDashing = false;
        cooldownRemaining = Mathf.Max(0f, dashingCooldown);
        
        if (rigid2D)
        {
            rigid2D.linearVelocityX = interrupted || !agentMovement ? 0f : agentMovement.TargetHorizontalSpeed;
        }
        
        // if (trailRenderer)
        // {
        //     trailRenderer.emitting = false;
        //     if (interrupted) trailRenderer.Clear();
        // }
    }
    
    public void ResetDashState()
    {
        CancelDash();

        cooldownRemaining = 0f;
        SetMaxDashCount();
    }

    
    public void CancelDash()
    {
        FinishDash(true);
        
        // if (!trailRenderer)
        // {
        //     return;
        // }
        //
        // trailRenderer.emitting = false;
        // trailRenderer.Clear();
    }

    public void SetMaxDashCount()
    {
        CurrentDashCount = maxDashCount;
    }

    public void CopyStats(AbstractAgentDash source)
    {
        dashingPower        = source.dashingPower;
        dashingTime         = source.dashingTime;
        dashingCooldown     = source.dashingCooldown;
        dashEndSlowdownTime = source.dashEndSlowdownTime;
        maxDashCount        = source.maxDashCount;

        SetMaxDashCount();
    }
}
