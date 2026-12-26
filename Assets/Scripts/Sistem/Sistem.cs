using UnityEngine;

/// Hangi sahneden başlanırsa başlansın ses, geçiş ve bildirim sistemini kurar.
public static class Sistem
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Kur()
    {
        Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load<GameObject>("Sistem")));
    }
}
