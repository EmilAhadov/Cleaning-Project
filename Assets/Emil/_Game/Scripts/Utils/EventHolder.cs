using UnityEngine;
using System;

public class EventHolder : MonoSingleton<EventHolder>
{
    public event Action e_OnEnemyDie;

    public void EnemyDie()
    {
        if (e_OnEnemyDie != null)
        {
            e_OnEnemyDie();
        }
    }

}
