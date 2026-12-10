using UnityEngine;
#if UNITY_WEBGL
using YG;
#endif


public class GameReadyAPI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if UNITY_WEBGL
    YG2.GameReadyAPI();
#endif

    }
}
