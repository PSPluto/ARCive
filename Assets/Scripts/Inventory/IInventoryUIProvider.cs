using Item.Instance;

namespace Inventory
{
    /// <summary>
    /// UIのプロバイダー（UIから情報を 渡す/受け取る）W
    /// </summary>
    public interface IInventoryUIProvider
    {
        public InventoryInstance Inventory{get;}
    }
}