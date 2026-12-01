using System;
using System.Collections.Generic;
using Item.Instance;

namespace Inventory
{
    public class InventoryInstance
    {
        // インベントリ本体
        private Item.Instance.ItemInstance[] _inventory;
        public IReadOnlyList<ItemInstance> InventoryArray => Array.AsReadOnly(_inventory);
        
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
            if (_inventory[index] == null)
            {
                _inventory[index] = item;
                return;
            }
            if (item.StackCount <= item.Definition.MaxStackSize)
            {
                _inventory[index] = item;
                return;
            }
            else
            {
                // commitでの整合性を保つために、値が不正でも何もしないだけにする。
                // throw new OverflowException("インスタンスのスタックサイズが不正です");
            }
        }
    }
}