using UnityEngine;

namespace sung_wook.Utils
{
    public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
         private static T _instance;

         public static T Instance
         {
             get
             {
                 if (_instance is null)
                 {
                     _instance = FindFirstObjectByType<T>();
                 }

                 if (_instance is null)
                 {
                     GameObject go = new GameObject(typeof(T).Name);
                     _instance = go.AddComponent<T>();
                 }
                 return _instance;
             }
         }

         protected virtual void Awake()
         {
             var managers = FindObjectsByType<T>(FindObjectsSortMode.None);
             
             if  (managers.Length > 1)
             {
                 Destroy(gameObject);
             }
         }

         protected virtual void OnDestroy()
         {
             if (_instance == this)
             {
                 _instance = null;
             }
         }
    }
}