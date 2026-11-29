
using UnityEngine;
using UnityEngine.UI;

public class ClipboardUI : MonoBehaviour
{

    [Header("Clipboard")]
    [SerializeField] private GameObject clipboardPanel;
    [SerializeField] private Button clipboardButtonToggle;
    [SerializeField] private Button closeButton;

    [Header("Tab Buttons")]
    [SerializeField] private Button recordsBtn;
    [SerializeField] private Button wasteSortedBtn;
    [SerializeField] private Button recycledWasteBtn;

    [Header("Content Pages")]
    [SerializeField] private GameObject recordsContentPanel;
    [SerializeField] private GameObject wasteSortedContentPanel;
    [SerializeField] private GameObject recycledWasteContentPanel;









    private void Awake()
    {
        clipboardPanel.SetActive(false);
        recordsContentPanel.SetActive(true);
        recycledWasteContentPanel.SetActive(false);
        wasteSortedContentPanel.SetActive(false);

    }

    private void OnEnable()
    {
        clipboardButtonToggle.onClick.AddListener(ToggleClipboard);

        closeButton.onClick.AddListener(CloseClipboard);

        recordsBtn.onClick.AddListener(ShowRecordPanel);
        wasteSortedBtn.onClick.AddListener(ShowWasteSortedPanel);
        recycledWasteBtn.onClick.AddListener(ShowRecycledWastePanel);

    }

    private void OnDisable()
    {
        clipboardButtonToggle.onClick.RemoveListener(ToggleClipboard);
        closeButton.onClick.RemoveListener(CloseClipboard);

        recordsBtn.onClick.RemoveListener(ShowRecordPanel);
        wasteSortedBtn.onClick.RemoveListener(ShowWasteSortedPanel);
        recycledWasteBtn.onClick.RemoveListener(ShowRecycledWastePanel);
    }

    private void ToggleClipboard()
    {
        if (!clipboardPanel.activeSelf)
        {
            OpenClipboard();
        }

        else
        {
            CloseClipboard();
        }
    }



    private void OpenClipboard()
    {
        clipboardPanel.SetActive(true);

        ShowRecordPanel ();
    }
    
    private void CloseClipboard()
    {
        clipboardPanel.SetActive(false);
    }

    private void ShowRecordPanel()
    {
        recordsContentPanel.SetActive(true);
        wasteSortedContentPanel.SetActive(false);
        recycledWasteContentPanel.SetActive(false);
    }

    private void ShowWasteSortedPanel()
    {
        recordsContentPanel.SetActive(false);
        wasteSortedContentPanel.SetActive(true);
        recycledWasteContentPanel.SetActive(false);
    }

    private void ShowRecycledWastePanel()
    {
        recordsContentPanel.SetActive(false);
        wasteSortedContentPanel.SetActive(false);
        recycledWasteContentPanel.SetActive(true);
    }
}
