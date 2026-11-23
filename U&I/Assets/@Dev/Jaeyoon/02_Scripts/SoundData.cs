using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundData", menuName = "Game/Sound Data")]
public class SoundData : ScriptableObject
{
    [Header("BGM")]
    public List<AudioClip> bgmClips = new List<AudioClip>();
    [Header("SFX")]
    public List<AudioClip> sfxClips = new List<AudioClip>();
}