using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
        
    public List<Projectile> _projectiles;
    
    private EnemyManager _enemyManager;
    private ProjectileShooter _projectileShooter;
    
    public void Initialize()
    {
        _projectileShooter.Initialize();
    }

    public void StartGameplay()
    {
        ActivateProjectileShooter();
    }

    public void FinishGameplay()
    {
        DeactivateProjectileShooter();
    }

    public void ActivateProjectileShooter()
    {
        //do something
    }

    public void DeactivateProjectileShooter()
    {
        //do something
    }
}
