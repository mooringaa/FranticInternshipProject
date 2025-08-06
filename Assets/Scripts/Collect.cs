using UnityEngine;

public class Collect : PlayerLevel
{
    [SerializeField] private float gemXP = 5f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered with: " + other.name); 
        if (other.CompareTag("Gem"))
        {
            Debug.Log("Collected gem!"); 

            currentXP += gemXP;

            if (currentXP >= currentLevelUpThreshold)
            {
                gemXP += gemXP * 0.24f;
                LevelUp();
            }

            Destroy(other.gameObject);
        }
    }
}