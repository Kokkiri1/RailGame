using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AtlanticButtonController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button atlanticButton;

    private void OnEnable()
    {
        if (atlanticButton != null)
        {
            // Listen for clicks via script
            atlanticButton.onClick.AddListener(OnAtlanticButtonClicked);
            
            // Highlight/Select the button immediately (useful for controller/keyboard UI)
            SelectAtlanticButton();
        }
    }

    private void OnDisable()
    {
        if (atlanticButton != null)
        {
            // Unsubscribe to prevent memory leaks or duplicate triggers
            atlanticButton.onClick.RemoveListener(OnAtlanticButtonClicked);
        }
    }

    public void SelectAtlanticButton()
    {
        if (atlanticButton != null && EventSystem.current != null)
        {
            // Clears current selection first so Unity reliably highlights the target button
            EventSystem.current.SetSelectedGameObject(null);
            atlanticButton.Select();
        }
    }

    private void OnAtlanticButtonClicked()
    {
        Debug.Log("Atlantic Canvas Button was clicked!");
        // Add your custom Atlantic action or scene logic here
    }
}
