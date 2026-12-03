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

         public static bool HasInstance => _instance != null;

         protected virtual bool Persistent => true;

         protected virtual void Awake()
         {
            if (_instance == null)
            {
                _instance = this as T;

                if (!Persistent) return;

                if (transform.parent != null)
                {
                    transform.SetParent(null);
                }

                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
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