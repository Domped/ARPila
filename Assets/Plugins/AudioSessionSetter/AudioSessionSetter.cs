using System.Runtime.InteropServices;
using UnityEngine;

namespace cpbs.Plugins
{
    public class AudioSessionSetter : MonoBehaviour
    {

        // -------------------------------------------------------------------------
        // MonoBehaviour Calls
        // -------------------------------------------------------------------------

        private void Awake()
        {
            SetAudioSession();
        }



        // -------------------------------------------------------------------------
        // Native Code Calls
        // -------------------------------------------------------------------------

#if UNITY_IOS
        [DllImport("__Internal")]
        private static extern void _SetAudioSession();

        // -------------------------------------------------------------------------
        public static void SetAudioSession()
        {
            Debug.Log("Volani _SetAudioSession()  1234");
            _SetAudioSession();
        }
#else
            // -------------------------------------------------------------------------
            public static void SetAudioSession()
            {
                //not implemented --> fallback
            }
#endif
    }
}
