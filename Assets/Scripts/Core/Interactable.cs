using Game.Player;
using UnityEngine;

namespace Game.Core
{
    public abstract class Interactable : MonoBehaviour
    {
        protected virtual void OnTriggerEnter(Collider other)
        {
            CarController player = other.GetComponentInParent<CarController>();
            if (player != null)
            {
                OnPlayerInteract(player);
            }
        }

        protected abstract void OnPlayerInteract(CarController player);

        public virtual void ResetState()
        {
        }
    }
}
