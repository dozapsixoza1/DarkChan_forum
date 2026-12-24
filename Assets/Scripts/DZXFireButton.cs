using UnityEngine;
using UnityEngine.EventSystems;
namespace DZX
{
    public class DZXFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public void OnPointerDown(PointerEventData e){DZXGameBootstrap.Instance.Player.FireHeld=true;}
        public void OnPointerUp(PointerEventData e){DZXGameBootstrap.Instance.Player.FireHeld=false;}
    }
}