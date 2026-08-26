using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Hanli.UI
{
    public class HoldableButton : Button
    {
        private float holdTime = 0.5f; // 初始延迟时间
        private float holdInterval = 0.1f; // 重复间隔时间

        protected override void Start()
        {
            base.Start();
        }

        public override void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (interactable)
            {
                InvokeRepeating("PressAction", holdTime, holdInterval);
            }
        }

        public override void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            CancelInvoke("PressAction");
        }

        private void PressAction()
        {
            onClick.Invoke();
        }
        
    }
}
