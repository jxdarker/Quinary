using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class ItemRenderer : SerializedMonoBehaviour, IPointerClickHandler
{
    public Image Image;
    public Image PowerBar;
    public Image FluidBar;
    public Image DamageBar;
    public Text Amount;
    public virtual void UpdateDisplay(ItemStack stack)
    {
        if (stack != null)
        {
            if (GetComponent<CanvasGroup>()) GetComponent<CanvasGroup>().alpha = 1;
            Image.SetSprite(stack.GetIcon(), stack.GetMaterial());
            if (stack.definition.MaxStackSize > 1)
            {
                Amount.gameObject.SetActive(true);
                Amount.text = stack.amount.ToString();
            }
            else Amount.gameObject.SetActive(false);
            if (stack.ShouldDisplayPowerBar())
            {
                PowerBar.gameObject.SetActive(true);
                var scale = (float)stack.CurrentPower() / stack.MaxPower();
                PowerBar.transform.localScale = new Vector3(1, float.IsNaN(scale) ? 0 : scale, 1);
            }
            else PowerBar.gameObject.SetActive(false);
            if (stack.ShouldDisplayFuelBar())
            {
                FluidBar.gameObject.SetActive(true);
                var scale = (float)stack.CurrentFluidAmount() / stack.MaxFluidAmount();
                FluidBar.transform.localScale = new Vector3(1, float.IsNaN(scale) ? 0 : scale, 1);
            }
            else FluidBar.gameObject.SetActive(false);
            if (stack.ShouldDisplayDamageBar())
            {
                DamageBar.gameObject.SetActive(true);
                var scale = (float) stack.GetDurabilityPercentage();
                DamageBar.transform.localScale = new Vector3(1, float.IsNaN(scale) ? 0 : scale, 1);
            }
            else DamageBar.gameObject.SetActive(false);
        }
    }

    public abstract void OnPointerClick(PointerEventData eventData);
}
