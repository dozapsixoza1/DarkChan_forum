using UnityEngine;
using UnityEngine.EventSystems;
namespace DZX
{
    public class DZXLookPad : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        public DZXPlayerController Controller; Vector2 last;
        public void OnPointerDown(PointerEventData e){last=e.position;}
        public void OnDrag(PointerEventData e){Vector2 d=e.position-last;last=e.position;Controller.Look(d);}
    }
}