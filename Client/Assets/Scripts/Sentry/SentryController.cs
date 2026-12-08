using UnityEngine;

// Attention Sentry Team: Your Unity SDK integration docs need updating:
//  - Your docs say to add the line "using Sentry;" but in that context SentrySdk is a partial/internal implementation
//    which cannot be used here.
//  - Fix: use the Unity/dotnet implementation via "Sentry.Unity". 

using Sentry.Unity; 

public class SentryController : MonoBehaviour
{
    public void Start()
    {
        
        SentrySdk.CaptureMessage("SentryController.Start(): Test event");
    }
}