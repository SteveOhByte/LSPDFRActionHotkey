using System.Windows.Forms;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Menus;
using OhPluginEssentials;

namespace LSPDFRActionHotkey
{
    public class ActionHotkey
    {
        public static ActionHotkey Instance => instance ?? (instance = new ActionHotkey());

        private static ActionHotkey instance;

        public void Intimidate()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.Intimidate);
            Input.KeyPress(Keys.CapsLock);
        }

        public void FlashBadge()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.ShowBadge);
            Input.KeyPress(Keys.CapsLock);
        }

        public void Dance()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.Dance);
            Input.KeyPress(Keys.CapsLock);
        }

        public void DrinkCoffee()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.DrinkCoffee);
            Input.KeyPress(Keys.CapsLock);
        }

        public void DrinkCola()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.DrinkCola);
            Input.KeyPress(Keys.CapsLock);
        }

        public void EatDonut()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.EatDonut);
            Input.KeyPress(Keys.CapsLock);
        }

        public void EatPsNqs()
        {
            Functions.SetPlayerInteractionAction(EInteractionActionType.EatPnQs);
            Input.KeyPress(Keys.CapsLock);
        }
    }
}