using UnityEngine;

public class DoorController : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] Transform interactionPoint;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip closeClip;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;

    public bool IsOpen { get; private set; }

    float leftAt = -1f;
    bool wasInRange;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        if (animator != null) animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (PauseMenu.IsPaused || EndScreens.Over) return;

        bool inRange = false;
        if (player != null)
        {
            Vector3 origin = interactionPoint != null ? interactionPoint.position : transform.position;
            Vector3 diff = player.position - origin;
            inRange = diff.sqrMagnitude <= range * range;
        }

        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(!IsOpen);
        }

        if (!inRange && wasInRange && IsOpen)
        {
            leftAt = Time.time;
        }
        else if (inRange)
        {
            leftAt = -1f;
        }

        wasInRange = inRange;

        if (IsOpen && !inRange && leftAt >= 0f && Time.time - leftAt >= closeDelay)
        {
            SetOpen(false);
        }
    }

    // Called by Animation Events on Door_Open (0.02 s) and Door_Close (0.58 s)
    public void PlayDoorSound(string eventName)
    {
        AudioClip clip = eventName == "door-shut" ? closeClip : openClip;
        if (clip == null) return;

        if (audioSource != null) audioSource.PlayOneShot(clip);
        else if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(clip);
    }
}
