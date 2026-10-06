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
            PlayOrSilence(_exploreTrack);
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
            if (isCombat != wasCombat) PlayOrSilence(isCombat ? _combatTrack : _exploreTrack);
        }

        private static void PlayOrSilence(MusicTrack track)
        {
            if (track != null) MusicManager.instance.Play(track);
            else MusicManager.instance.Stop();
        }
    }
}
