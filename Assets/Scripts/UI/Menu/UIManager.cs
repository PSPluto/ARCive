using UI.Menu.InventoryUI;
using UI.Menu.Map;
using UI.Menu.Settings;

namespace UI.Menu
{
    public class UIManager
    {
        // == 参照
        private InventoryUIManager inventoryUI =  new InventoryUIManager();
        public MapUIManager mapUI  = new MapUIManager();
        public SettingsUIManager settingsUI = new SettingsUIManager();
        
        // == 変数
        private MenuID currentMenu = MenuID.Closed;
        
        public void DisplayUI(MenuID menuID)
        {
            if (currentMenu != MenuID.Closed)
            {
                ChangeUI();
            }
            switch ((int)menuID)
            {
                case 1:
                    break;
            }
            
        }

        private void ChangeUI()
        {
            
        }

        private BaseUIManager MenuIDtoInstance(MenuID menuID)
        {
            return menuID switch
            {
                MenuID.Closed => null,
                MenuID.InventoryUI => inventoryUI,
                MenuID.MapUI => mapUI,
                MenuID.SettingsUI => settingsUI,
                _ => null,
            };
        }
    }

    public enum MenuID
    {
        Closed = 0,
        InventoryUI,
        MapUI,
        SettingsUI,
    }
}