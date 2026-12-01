using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Makes world-space UI buttons reliable with XR controller rays.
// If the trigger is pressed and released while a ray points at a button,
// and Unity's UI system did not register the click, this clicks the button.
// Also logs (tag XRBTN) what happens, to help with debugging on the headset.
public class XRButtonClickHelper : MonoBehaviour
{
    private NearFarInteractor[] interactors;
    private Button pressedButton;
    private NearFarInteractor pressingInteractor;
    private bool unityClicked;

    void Start()
    {
        interactors = FindObjectsByType<NearFarInteractor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var b = button;
            b.onClick.AddListener(() => { unityClicked = true; Debug.Log($"XRBTN Unity click on {b.name}"); });
        }
        Debug.Log($"XRBTN helper ready, interactors={interactors.Length}");
    }

    void Update()
    {
        foreach (var nf in interactors)
        {
            if (nf == null || !nf.isActiveAndEnabled) continue;
            var press = nf.uiPressInput;

            if (press.ReadWasPerformedThisFrame())
            {
                Button hovered = HoveredButton(nf);
                Debug.Log($"XRBTN press {nf.handedness} hovered={(hovered ? hovered.name : "none")}");
                if (hovered != null)
                {
                    pressedButton = hovered;
                    pressingInteractor = nf;
                    unityClicked = false;
                }
            }

            if (nf == pressingInteractor && press.ReadWasCompletedThisFrame())
            {
                Button hovered = HoveredButton(nf);
                Debug.Log($"XRBTN release {nf.handedness} hovered={(hovered ? hovered.name : "none")} unityClicked={unityClicked}");
                pendingButton = pressedButton;
                pendingUntil = Time.unscaledTime + 0.15f; // give Unity's own click a moment to arrive
                pressedButton = null;
                pressingInteractor = null;
            }
        }

        if (pendingButton != null && Time.unscaledTime >= pendingUntil)
        {
            if (!unityClicked && pendingButton.isActiveAndEnabled && pendingButton.interactable)
            {
                Debug.Log($"XRBTN backup click on {pendingButton.name}");
                unityClicked = true;
                pendingButton.onClick.Invoke();
            }
            pendingButton = null;
        }
    }

    private Button pendingButton;
    private float pendingUntil;

    private static Button HoveredButton(NearFarInteractor nf)
    {
        if (!nf.TryGetCurrentUIRaycastResult(out RaycastResult hit) || hit.gameObject == null) return null;
        return hit.gameObject.GetComponentInParent<Button>();
    }
}
