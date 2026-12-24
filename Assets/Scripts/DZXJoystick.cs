using UnityEngine;
using UnityEngine.EventSystems;
namespace DZX
{
    public class DZXJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform Knob; public DZXPlayerController Controller;
        RectTransform rect;
        void Awake(){rect=GetComponent<RectTransform>();}
        public void OnPointerDown(PointerEventData e){OnDrag(e);}
        public void OnDrag(PointerEventData e)
        {
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out Vector2 p))
            {
                Vector2 half=rect.sizeDelta*.5f;Vector2 v=new Vector2(p.x/half.x,p.y/half.y);v=Vector2.ClampMagnitude(v,1);
                Knob.anchoredPosition=new Vector2(v.x*half.x*.55f,v.y*half.y*.55f);Controller.MoveInput=v;
            }
        }
        public void OnPointerUp(PointerEventData e){Knob.anchoredPosition=Vector2.zero;Controller.MoveInput=Vector2.zero;}
    }
}