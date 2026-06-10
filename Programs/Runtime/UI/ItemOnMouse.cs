using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemOnMouse : MonoBehaviour
{
    public ItemStorage storage;
    public ItemStack stack;
    public void Initialize(ItemStorage storage, ItemStack stack)
    {
        gameObject.SetActive(true);
        this.storage = storage;
        this.stack = stack;

        transform.GetChild(0).gameObject.GetComponent<Image>().sprite = stack.GetIcon();
        transform.GetChild(1).gameObject.GetComponent<Text>().text = stack.amount.ToString();

    }
    public void Done()
    {
        gameObject.SetActive(false);
    }
}
