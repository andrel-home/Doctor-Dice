using System.Collections;
using UnityEngine;
using System;


public class AudioManager : MonoBehaviour
{   

    // public Sound[] sounds;

    // void Awake(){
    //     foreach (Sound s in sounds){
    //         // sets the parameters of the Audio Source
    //         // Ternary operators are for defaul values
    //         if (s.audioObject) {
    //             s.source = s.audioObject.AddComponent<AudioSource>();
    //         } else{
    //             s.source = gameObject.AddComponent<AudioSource>();
    //         }
            
    //         if (s.clip == null)
    //             continue;
    //         s.source.clip = s.clip;

    //         s.source.volume = s.volume;
    //         s.source.loop = s.loop;
    //         s.source.spatialBlend = s.spatialBlend;
    //         s.source.pitch = s.pitch;
    //         if (s.playOnStart)
    //             s.source.Play();
    //     }
    // }

    public enum SequenceType{
        Ordered,
        Random
    }
    public IEnumerator PlaySequence(SequenceType sequenceType, AudioSource[] sequenceSounds, float sequenceDelay, bool loop){
        // Play sounds in a sequence, either the sounds can be played in order or randomly
        // The sequenceDelay is the time between each sound
        // The soundSequence is an array of sounds to be played
        do{
            switch (sequenceType) {
                case SequenceType.Ordered:
                    foreach(AudioSource sound in sequenceSounds) {
                        sound.Play();
                        yield return new WaitForSeconds(sequenceDelay);
                    }
                    break;

                case SequenceType.Random:
                    foreach(AudioSource sound in sequenceSounds) {
                        int randomIndex = UnityEngine.Random.Range(0, sequenceSounds.Length);
                        AudioSource source = sequenceSounds[randomIndex];
                        source.Play();
                        yield return new WaitForSeconds(sequenceDelay);
                    }
                    break;
            }
        } while (loop);
    }

    public void PlaySound(Sound sound) {

        if (sound.clip == null) return;

        if (sound.audioObject) {
            sound.source = sound.audioObject.AddComponent<AudioSource>();
        } else{
            sound.source = gameObject.AddComponent<AudioSource>();
        }

        sound.source.clip = sound.clip;
        sound.source.volume = sound.volume;
        sound.source.loop = sound.loop;
        sound.source.spatialBlend = sound.spatialBlend;
        sound.source.pitch = sound.pitch;
        sound.source.Play();

        StartCoroutine(DestroyAudio(sound, sound.source));
    }


    public AudioClip FindSound(string name){
        // Tries to find sound in array
        // If it doesn't it'll find it in the 
        // Audio folder in assets
        AudioClip audioClip;

        audioClip = Resources.Load<AudioClip>("Audio/" + name);

        if (!audioClip) {
            Debug.LogWarning("AudioManager: Could not find sound [" + name + "]");
            return null;
        }
        return audioClip;
    }

    IEnumerator DestroyAudio (Sound sound, AudioSource source) {
        // Destroys the Audio Source
        while (source.isPlaying) {
            yield return new WaitForSeconds(0.1f);
        }
        Destroy(source);
    }

}

