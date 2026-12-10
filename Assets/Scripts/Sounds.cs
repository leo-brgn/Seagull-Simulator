using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip LandingAudioClip;
    public AudioClip JumpAudioClip;
    public AudioClip WingAudioClip;

    public AudioClip ShoutClip;
    public AudioClip[] FootstepAudioClips;
    [Range(0, 1)] public float FootstepAudioVolume = 0.1f;

    // Two reused sources instead of a new AudioSource per sound (AudioSource.PlayClipAtPoint):
    // wing flaps and footsteps fire about 16 times a second.
    // Not solved by this: the WebGL player of Unity 2022.3.3f1 stops playing new sounds after
    // roughly 680 of them and logs FMOD createDSP errors every frame (known engine bug,
    // "FMOD errors in the browser console when audio is played with PlayOneShot frequently").
    private AudioSource _worldSource; // 3D, at the seagull, like PlayClipAtPoint(transform.position)
    private AudioSource _voiceSource; // 2D, full volume

    private AudioSource CreateSource(float spatialBlend)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = spatialBlend;
        source.dopplerLevel = 0f;
        return source;
    }

    // A sound at the seagull's position.
    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (_worldSource == null) _worldSource = CreateSource(1f);
        _worldSource.PlayOneShot(clip, volume);
    }

    // A sound at full volume wherever the camera is, e.g. the seagull's call.
    public void PlayVoice(AudioClip clip)
    {
        if (clip == null) return;
        if (_voiceSource == null) _voiceSource = CreateSource(0f);
        _voiceSource.PlayOneShot(clip);
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            if (FootstepAudioClips.Length > 0)
            {
                var index = Random.Range(0, FootstepAudioClips.Length);
                Play(FootstepAudioClips[index], FootstepAudioVolume);
            }
        }
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            Play(LandingAudioClip, FootstepAudioVolume);
        }
    }

    private void OnWingflap(AnimationEvent animationEvent)
    {
        Play(WingAudioClip, FootstepAudioVolume);
    }

    // Not named OnShout: PlayerInput sends an "OnShout" message for the F key to every component
    // on the seagull, and calling this with an InputValue threw a MissingMethodException.
    private void OnShoutAnimation(AnimationEvent animationEvent)
    {
        Play(ShoutClip, FootstepAudioVolume);
    }


}
