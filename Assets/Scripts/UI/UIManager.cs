using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
namespace UI
{
    public class UIManager:MonoBehaviour
    {
        [Header("Endgame")]
        [SerializeField] private Sprite _victory;
        [SerializeField] private Sprite _defeat;
        [SerializeField] private Image _endgameImage;

        private void GameoverSubscribe() => ActionsManager.instance.OnGameOver += OnGameOver;
        private void GameoverUnsubscribe() => ActionsManager.instance.OnGameOver -= OnGameOver;
        private void Start()
        {
            _endgameImage.enabled = false;
            GameoverSubscribe();
        }

        private void OnGameOver(bool isVictory)
        {
            _endgameImage.sprite = isVictory ? _victory : _defeat; 
            _endgameImage.enabled = true;
        }

    }
}