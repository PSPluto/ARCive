using System.Collections.Generic;
using Item.Instance;

namespace Inventory
{
    public class InventoryInstance
    {
        // インベントリ本体
        private Item.Instance.ItemInstance[] _inventory;
        public IReadOnlyList<ItemInstance> InventoryAllay => _inventory;
        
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
            _inventory[index] = item;
        }
    }
}