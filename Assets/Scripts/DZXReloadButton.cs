using UnityEngine;
using UnityEngine.EventSystems;
namespace DZX
{
    public class DZXReloadButton : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData e){DZXGameBootstrap.Instance.Reload();}
    }
}