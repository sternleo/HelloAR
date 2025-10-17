using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARSession))]
public class SafeARSessionStart : MonoBehaviour
{
    ARSession session;

    void Awake() => session = GetComponent<ARSession>();

    IEnumerator Start()
    {
        while (!Application.isFocused || !ARSession.state.Equals(ARSessionState.Ready))
            yield return null;

        session.enabled = false;
        yield return null;
        session.enabled = true;
    }
}
