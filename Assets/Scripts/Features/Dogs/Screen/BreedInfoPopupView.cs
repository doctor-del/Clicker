using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BreedInfoPopupView : MonoBehaviour
{
    [SerializeField]
    private RectTransform _background;

    [SerializeField]
    private TMP_Text _titleText;

    [SerializeField]
    private TMP_Text _descriptionText;

    [SerializeField]
    private Button _okButton;

    private void Awake()
    {
        _okButton.onClick.AddListener(Hide);
    }

    private void OnDestroy()
    {
        _okButton.onClick.RemoveListener(Hide);
    }

    public void Show(string title, string description)
    {
        _titleText.text = title;
        _descriptionText.text = description;
        
        gameObject.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_background);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}