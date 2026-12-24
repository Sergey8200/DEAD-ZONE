using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButtonInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ActionType { Fire, Reload }
    public ActionType action;
    public WeaponController weapon;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (weapon == null) return;
        if (action == ActionType.Fire) weapon.Fire();
        else weapon.Reload();
    }
    public void OnPointerUp(PointerEventData eventData) { }
}
