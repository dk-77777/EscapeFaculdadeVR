using UnityEngine;

// The stock Cardboard reticle requires these messages. Selection and focus are
// owned by VRGazeInteractor, so these callbacks never execute gameplay actions.
public class VRPointerMessageReceiver : MonoBehaviour
{
    [UnityEngine.Scripting.Preserve]
    public void OnPointerEnter()
    {
    }
    [UnityEngine.Scripting.Preserve]
    public void OnPointerExit()
    {
    }
    [UnityEngine.Scripting.Preserve]
    public void OnPointerClick()
    {
    }
}
