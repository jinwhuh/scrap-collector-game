using UnityEngine;

// Drives the character model's Animator (Starter Assets controller) from the player's movement,
// and plays footstep sounds from the animation's footstep events.
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] AudioClip[] footsteps;
    [SerializeField, Range(0f, 1f)] float footstepVolume = 0.35f;
    [SerializeField] float runAnimSpeed = 5.5f; // speed the run clip was made for; faster plays it faster

    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly int MotionSpeedId = Animator.StringToHash("MotionSpeed");
    static readonly int GroundedId = Animator.StringToHash("Grounded");

    Animator animator;
    CharacterController controller;
    AudioSource audioSource;

    void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponentInParent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        animator.SetBool(GroundedId, true); // the yard is flat, so the player is always grounded
    }

    void Update()
    {
        Vector3 v = controller.velocity;
        float speed = new Vector2(v.x, v.z).magnitude;
        animator.SetFloat(SpeedId, speed, 0.1f, Time.deltaTime);
        animator.SetFloat(MotionSpeedId, Mathf.Max(1f, speed / runAnimSpeed));
    }

    // Animation events from the Starter Assets clips.
    void OnFootstep(AnimationEvent e)
    {
        if (e.animatorClipInfo.weight < 0.5f || footsteps.Length == 0 || audioSource == null) return;
        audioSource.PlayOneShot(footsteps[Random.Range(0, footsteps.Length)], footstepVolume);
    }

    void OnLand(AnimationEvent e) { }
}
