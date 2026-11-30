using UnityEngine;

public class ResourceManager
{
    public static ResourceManager Instance { get; }

    public T Load<T>(string path) where T : class
    {
        return null;
    }
}
