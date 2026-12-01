using System;
using System.Collections.Generic;
using Item.Instance;
using UnityEngine.UIElements;

namespace Inventory
{
    public class InventoryInstance
    {
        // インベントリ本体
        private Item.Instance.ItemInstance[] _inventory;
        public IReadOnlyList<ItemInstance> InventoryArray => _inventory;
        
        // コンストラクタ
        public InventoryInstance(int size)
        {
            _inventory = new Item.Instance.ItemInstance[size];
        }
        
        /// <summary>
        /// 特定のスロットにアイテムをセットする
        /// </summary>
        /// <param name="item">アイテムインスタンス</param>
        /// <param name="index">場所</param>
        public void SetItem(ItemInstance item, int index)
        {
            if (item.StackCount > item.Definition.MaxStackSize)
            {
                throw new OverflowException("インスタンスのスタックサイズが不正です");
                return;
            }
            _inventory[index] = item;
        }
    }
}