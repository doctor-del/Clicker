using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BreedItemView : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _indexText;

    [SerializeField]
    private TMP_Text _nameText;

    [SerializeField]
    private Button _button;

    [SerializeField]
    private GameObject _loader;

    private string _breedId;

    public string BreedId => _breedId;

    public event Action<string> Clicked;

    private void Awake()
    {
        _button.onClick.AddListener(OnClick);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    public void Initialize(int index, string breedId, string breedName)
    {
        _breedId = breedId;
        _indexText.text = index.ToString();
        _nameText.text = breedName;
        ShowLoader(false);
    }

    public void ShowLoader(bool show)
    {
        _loader.SetActive(show);
    }

    private void OnClick()
    {
        Clicked?.Invoke(_breedId);
    }
}