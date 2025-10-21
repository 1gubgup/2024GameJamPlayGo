using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;


/// <summary>
/// UI事件监听器：管理所有的UGUI事件，提供事件参数  类似于EventTrigger
/// 附加到需要交互的UI元素上，用于监听用户的操作
/// </summary>
public class UIEventListener : MonoBehaviour, IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerClickHandler,
        IInitializePotentialDragHandler,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler,
        IDropHandler,
        IScrollHandler,
        IUpdateSelectedHandler,
        ISelectHandler,
        IDeselectHandler,
        IMoveHandler,
        ISubmitHandler,
        ICancelHandler
{
   

    public delegate void PointEventHandler(PointerEventData evnetData);
    public delegate void BaseEventHandler(BaseEventData evnetData);
    public delegate void AxisEventHandler(AxisEventData evnetData);

    public event PointEventHandler PointDown;
    public event PointEventHandler PointUp;
    public event PointEventHandler PointClick;
    public event PointEventHandler Scroll;
    public event PointEventHandler Drop;
    public event PointEventHandler EndDrag;
    public event PointEventHandler Drag;
    public event PointEventHandler BeginDrag;
    public event PointEventHandler InitializePotentialDrag;
    public event PointEventHandler PointerExit;
    public event BaseEventHandler PointerEnter;
    public event BaseEventHandler Cancel;
    public event BaseEventHandler Submit;
    public event AxisEventHandler Move;
    public event BaseEventHandler Deselect;
    public event BaseEventHandler Select;
    public event BaseEventHandler UpdateSelected;

        

        
        
        

    public static UIEventListener GetListener(Transform tf){
    UIEventListener uiEvent = tf.GetComponent<UIEventListener>();
        if (uiEvent==null)uiEvent=tf.AddComponent<UIEventListener>();
        return uiEvent;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        //Debug.Log("OnPointerClick");
        if (PointClick != null) PointClick(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        //Debug.Log("OnPointerDown");
        if (PointDown != null) PointDown(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //Debug.Log("OnPointerUp");
        if (PointUp != null) PointUp(eventData);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("OnPointerEnter");
        if (PointerEnter != null) PointerEnter(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("OnPointerExit");
        if (PointerExit != null) PointerExit(eventData);
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        //Debug.Log("OnInitializePotentialDrag");
        if (InitializePotentialDrag != null) InitializePotentialDrag(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("OnBeginDrag");
        if (BeginDrag != null) BeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("OnDrag");
        if (Drag != null) Drag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //Debug.Log("OnEndDrag");
        if (EndDrag != null) EndDrag(eventData);
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log("OnDrop");
        if (Drop != null) Drop(eventData);
    }

    public void OnScroll(PointerEventData eventData)
    {
        //Debug.Log("OnScroll");
        if (Scroll != null) Scroll(eventData);
    }

    public void OnUpdateSelected(BaseEventData eventData)
    {
        //Debug.Log("OnUpdateSelected");
        if (UpdateSelected != null) UpdateSelected(eventData);
    }

    public void OnSelect(BaseEventData eventData)
    {
        //Debug.Log("OnSelect");
        if (Select != null) Select(eventData);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        //Debug.Log("OnDeselect");
        if (Deselect != null) Deselect(eventData);
    }

    public void OnMove(AxisEventData eventData)
    {
        //Debug.Log("OnMove");
        if (Move != null) Move(eventData);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        //Debug.Log("OnSubmit");
        if (Submit != null) Submit(eventData);
    }

    public void OnCancel(BaseEventData eventData)
    {
        //Debug.Log("OnCancel");
        if (Cancel != null) Cancel(eventData);
    }

}
