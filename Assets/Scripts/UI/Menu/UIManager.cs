using System;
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
        
        private BaseUIManager currentUI;
        
        public void DisplayUI(MenuID menuID)
        {
            ChangeUI(MenuIDtoInstance(menuID));
        }

        private void ChangeUI(BaseUIManager UIRef)
        {
            if (ReferenceEquals(currentUI, UIRef))
            {
                return;
            }

            currentUI?.Close();
            UIRef?.Open();
            currentUI = UIRef;
        }

        private BaseUIManager MenuIDtoInstance(MenuID menuID)
        {
            return menuID switch
            {
                MenuID.Closed => null,
                MenuID.InventoryUI => inventoryUI,
                MenuID.MapUI => mapUI,
                MenuID.SettingsUI => settingsUI,
                _ => throw new ArgumentOutOfRangeException(nameof(menuID), menuID, "Unknown menu ID."),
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