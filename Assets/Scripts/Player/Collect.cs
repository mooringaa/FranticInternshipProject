using UnityEngine;

public class Collect : PlayerLevel
{
    [SerializeField] private float gemXP = 5f;
    //[SerializeField] private AudioSource gemCollectSound;
    //[SerializeField] private AudioSource levelUpSound;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered with: " + other.name); 
        if (other.CompareTag("Gem"))
        {
            Debug.Log("Collected gem!"); 
            currentXP += gemXP;
            //gemCollectSound.Play();

            if (currentXP >= currentLevelUpThreshold)
            {
                LevelUp();
                //levelUpSound.Play();
            }

            Destroy(other.gameObject);
        }
    }
}