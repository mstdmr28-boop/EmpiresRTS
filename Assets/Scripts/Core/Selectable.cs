using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Data;

namespace EmpiresRTS.Core
{
    public interface ISelectable
    {
        Player Owner { get; }
        bool IsSelected { get; set; }
        void OnSelected();
        void OnDeselected();
    }

    public class Selectable : MonoBehaviour, ISelectable
    {
        [SerializeField] private Player owner;
        [SerializeField] private GameObject selectionIndicator;

        public Player Owner => owner;
        public bool IsSelected { get; set; }

        public void SetOwner(Player player) => owner = player;

        public virtual void OnSelected()
        {
            IsSelected = true;
            if (selectionIndicator != null)
                selectionIndicator.SetActive(true);
            GameEvents.RaiseSelectionChanged(this);
        }

        public virtual void OnDeselected()
        {
            IsSelected = false;
            if (selectionIndicator != null)
                selectionIndicator.SetActive(false);
        }
    }
}
