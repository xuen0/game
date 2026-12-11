using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    public AudioClip[] FootstepAudioClips;
    [Range(0, 1)] public float FootstepAudioVolume = 0.5f;
    private CharacterController _controller;
    private AudioSource audioSource;
    public GameObject leftParticle;
    public GameObject rightParticle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _controller = GetComponentInParent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            switch (animationEvent.stringParameter)
            {
                case "leftFootDown":
                    leftParticle.GetComponent<ParticleSystem>().Play();
                    break;
                case "rightFootDown":
                    rightParticle.GetComponent<ParticleSystem>().Play();
                    break;
                default:
                    GetComponentInChildren<ParticleSystem>().Play();
                    break;
            }
            if (FootstepAudioClips.Length > 0)
            {
                
                var index = Random.Range(0, FootstepAudioClips.Length);
                audioSource.clip = FootstepAudioClips[index];
                audioSource.Play(); 
                //AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(_controller.center), FootstepAudioVolume);
            }
        }
    }
}
