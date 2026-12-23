using Core.Controls;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpController : MonoBehaviour, IControl
{
    [SerializeField] protected InputActionReference jumpInput;
    [SerializeField] protected bool grounded = true;
    [SerializeField] protected bool direction = true;

    protected enum Type
    {
        Jump, CrouchJump, DoubleJump, Glide, None
    }

    protected Type state { get; set; } = Type.None;
    protected float? time = null;

    protected void Awake()
    {
        this.Link(jumpInput);
        enabled = false;
    }

    public void Begin()
    {
        if (grounded)
        {
            state = direction ? Type.Jump : Type.CrouchJump;
            enabled = false;
            time = null;
            Debug.Log($"Begin {state}");
            return;    
        }
        
        state = Type.DoubleJump;
        enabled = true;
        time = Time.time;
    }

    protected void Update()
    {
        if (!time.HasValue)
        {
            enabled = false;
            state = Type.None;
            return;
        }

        if (Time.time - time > 0.4f)
        {
            enabled = false;
            state = Type.Glide;
            Debug.Log($"Begin {state}");
            return;
        }
    }

    public void End()
    {
        Debug.Log($"End {state}");
        enabled = false;
    }

    protected void OnDestroy()
    {
        this.Unlink(jumpInput);
    }
}