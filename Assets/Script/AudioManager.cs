using UnityEditor.Rendering;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField]private AudioSource sfxAudioSource;
    [SerializeField]private AudioSource MusicAudioSource;
    [SerializeField]private AudioClip bulletSound;
    [SerializeField]private AudioClip enemyBulletSound;
    public static AudioManager instance;
    void Start()
    {
        instance=this;
    }
    public void ChangetheMusicToBullet()
    {
        MusicAudioSource.Play();
    }
    public void PlayBulletSound()
    {
        sfxAudioSource.PlayOneShot(bulletSound);
    }
    public void PlayEnemyBulletSound()
    {
        if (enemyBulletSound != null)
            sfxAudioSource.PlayOneShot(enemyBulletSound);
    }
    void Update()
    {
        
    }
}