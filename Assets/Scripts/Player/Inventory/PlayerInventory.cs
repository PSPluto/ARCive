using Inventory;
using Item.Instance;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerInventory :  MonoBehaviour,IInventoryUIProvider
    {
        // ここでは各スロットに役割を設ける
        public InventoryInstance Inventory { get; } = new InventoryInstance(24);
    }
}