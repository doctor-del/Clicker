using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class DogsView : MonoBehaviour
{
    [SerializeField]
    private Transform _content;

    [SerializeField]
    private BreedItemView _breedItemPrefab;

    [SerializeField]
    private GameObject _loader;

    [SerializeField]
    private BreedInfoPopupView _popup;

    private readonly List<BreedItemView> _items = new();

    public event Action<string> BreedClicked;

    public void ShowLoader(bool show)
    {
        _loader.SetActive(show);
    }

    public void Clear()
    {
        foreach (var item in _items)
        {
            item.Clicked -= OnBreedItemClicked;
            Destroy(item.gameObject);
        }
        _items.Clear();
    }

    public void AddBreed(int index, string breedId, string breedName)
    {
        var item = Instantiate(_breedItemPrefab, _content);
        item.Initialize(index, breedId, breedName);
        item.Clicked += OnBreedItemClicked;
        _items.Add(item);
    }

    private void OnBreedItemClicked(string id)
    {
        BreedClicked?.Invoke(id);
    }

    public void ShowPopup(string title, string description)
    {
        _popup.Show(title, description);
    }

    public void HidePopup()
    {
        _popup.Hide();
    }

    public void ShowBreedLoader(string breedId, bool show)
    {
        foreach (var item in _items)
        {
            if (item.BreedId == breedId)
            {
                item.ShowLoader(show);
                return;
            }
        }
    }
}