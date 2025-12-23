using UnityEngine;

public class Team : MonoSingleton<Team>
{
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
}
