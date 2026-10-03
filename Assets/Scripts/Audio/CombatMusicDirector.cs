using System.Collections.Generic;
using Actors.AI;
using Core;
using UnityEngine;

namespace Audio
{
    public class CombatMusicDirector : MonoBehaviour
    {
        [SerializeField] private MusicTrack _exploreTrack;
        [SerializeField] private MusicTrack _combatTrack;

        private readonly HashSet<IHunter> _hunters = new();

        private void Start()
        {
            ActionsManager.instance.OnHuntingChanged += OnHuntingChanged;
            MusicManager.instance.Play(_exploreTrack);
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnHuntingChanged -= OnHuntingChanged;
        }

        private void OnHuntingChanged(IHunter hunter, bool isHunting)
        {
            bool wasCombat = _hunters.Count > 0;

            if (isHunting) _hunters.Add(hunter);
            else _hunters.Remove(hunter);

            bool isCombat = _hunters.Count > 0;
            if (isCombat != wasCombat)
                MusicManager.instance.Play(isCombat ? _combatTrack : _exploreTrack);
        }
    }
}
