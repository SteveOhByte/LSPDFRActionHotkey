using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security;
using System.Windows.Forms;
using LiteConfig;
using LSPD_First_Response.Mod.API;
using Microsoft.Win32;
using OhPluginEssentials;
using Rage;

namespace LSPDFRActionHotkey
{
    public class Main : Plugin
    {
        public static Keys intimidateKey = Keys.H;
        public static Keys flashBadgeKey = Keys.T;
        public static Keys danceKey = Keys.Z;
        public static Keys coffeeKey = Keys.X;
        public static Keys colaKey = Keys.C;
        public static Keys donutKey = Keys.Oemcomma;
        public static Keys pNqKey = Keys.OemPeriod;
        
        private static Logger Logger;
        private static string config = AppDomain.CurrentDomain.BaseDirectory + @"\plugins\LSPDFR\LSPDFRActionHotkey\config.lc";
        
        private static readonly Version assemblyVersion = Assembly.GetExecutingAssembly().GetName().Version;
        private static readonly string version = $"{assemblyVersion.Major}.{assemblyVersion.Minor}.{assemblyVersion.Build}";
        
        private Prompt associationPrompt;
        private const float associationWaitTime = 15.0f;
        private float associationWaitTimer = 0.0f;

        private Dictionary<Keys, Action> keyActions = new Dictionary<Keys, Action>();
        
        public override void Initialize()
        {
            Game.LogTrivial("LSPDFRActionHotkey Initializing...");
            Logger = new Logger();

            if (!File.Exists(config))
            {
                File.Create(config).Close();
                LC.WriteValue(config, "Intimidate Key",  Keys.H);
                LC.WriteValue(config, "Flash Badge Key",  Keys.T);
                LC.WriteValue(config, "Dance Key",  Keys.Z);
                LC.WriteValue(config, "Drink Coffee Key",  Keys.X);
                LC.WriteValue(config, "Drink Cola Key",  Keys.C);
                LC.WriteValue(config, "Eat Donut Key",  Keys.Oemcomma);
                LC.WriteValue(config, "Eat PsNqs Key",  Keys.OemPeriod);
            }
            else
            {
                intimidateKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Intimidate Key"), true);
                flashBadgeKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Flash Badge Key"), true);
                danceKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Dance Key"), true);
                coffeeKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Drink Coffee Key"), true);
                colaKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Drink Cola Key"), true);
                donutKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Eat Donut Key"), true);
                pNqKey = (Keys)Enum.Parse(typeof(Keys), LC.ReadString(config, "Eat PsNqs Key"), true);
            }
            
            Functions.OnOnDutyStateChanged += OnOnDutyStateChangedHandler;
            
            Logger.Log($"LSPDFRActionHotkey v {version} has been initialized at {DateTime.Now}");
            
            if (LCNotAssociated())
            {
                // Allow association choice for 10 seconds, then exit the checking loop
                associationPrompt = Prompt.DisplayPrompt("Press ~y~Y ~w~to connect .lc", "files to Notepad", TimeSpan.FromSeconds(associationWaitTime));
                GameFiber.StartNew(AssociateFiles);
            }

            keyActions.Add(intimidateKey, ActionHotkey.Instance.Intimidate);
            keyActions.Add(flashBadgeKey, ActionHotkey.Instance.FlashBadge);
            keyActions.Add(danceKey, ActionHotkey.Instance.Dance);
            keyActions.Add(coffeeKey, ActionHotkey.Instance.DrinkCoffee);
            keyActions.Add(colaKey, ActionHotkey.Instance.DrinkCola);
            keyActions.Add(donutKey, ActionHotkey.Instance.EatDonut);
            keyActions.Add(pNqKey, ActionHotkey.Instance.EatPsNqs);
            
            GameFiber.StartNew(KeyListener);
        }

        private void KeyListener()
        {
            while (true)
            {
                GameFiber.Yield();

                if (Game.LocalPlayer.Character.CurrentVehicle != null) continue;

                foreach (KeyValuePair<Keys, Action> keyAction in keyActions)
                {
                    if (Game.IsKeyDown(keyAction.Key))
                    {
                        keyAction.Value.Invoke();
                        GameFiber.Wait(500); // Prevent multiple triggers
                    }
                }
            }
        }

        private void AssociateFiles()
        {
            while (associationWaitTimer < associationWaitTime)
            {
                associationWaitTimer += Game.FrameTime;
                GameFiber.Yield();
                
                if (Game.IsKeyDown(Keys.Y))
                {
                    try
                    {
                        CreateFileAssociation();
                    }
                    catch (SecurityException ex)
                    {
                        Logger.Log($"The plugin attempted to associate .lc files with Notepad, but was denied access: {ex.Message}");
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        Logger.Log($"The plugin attempted to associate .lc files with Notepad, but was denied access: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(ex.Message);
                    }
                    associationPrompt.Stop();
                    break;
                }
            }
        }

        private bool LCNotAssociated()
        {
            string extension = ".lc";
            // Use HashSet to avoid adding duplicate keys.
            HashSet<string> registryBasePaths = new HashSet<string> {
                @"Software\Classes\" + extension,
            };

            foreach (string registryPath in registryBasePaths)
            {
                // Check Registry.CurrentUser
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath))
                {
                    if (key != null)
                    {
                        return false;  // Association exists
                    }
                }
        
                // Check Registry.LocalMachine
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(registryPath))
                {
                    if (key != null)
                    {
                        return false;  // Association exists
                    }
                }

                // Check Registry.ClassesRoot
                using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(registryPath))
                {
                    if (key != null)
                    {
                        return false;  // Association exists
                    }
                }
            }

            return true;  // No association found
        }
        
        private void CreateFileAssociation()
        {
            string extension = ".lc";
            string keyName = @"Software\Classes\" + extension;

            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(keyName))
            {
                if (key != null)
                {
                    key.SetValue("", "LiteConfigFile");
                    using (RegistryKey subKey = key.CreateSubKey(@"shell\open\command"))
                    {
                        subKey.SetValue("", "notepad.exe \"%1\"");
                        Logger.Log($"{extension} files are now associated with Notepad.");
                    }
                }
                else
                {
                    Logger.Log("Failed to create file association.");
                }
            }
        }

        public override void Finally()
        {
            Logger.Log($"LSPDFRActionHotkey v {version} has been cleaned up");
        }
        
        private void OnOnDutyStateChangedHandler(bool onDuty)
        {
            if (onDuty)
            {
                Logger.Log($"LSPDFRActionHotkey v {version} has been loaded");

                Notification.DisplayNotification(TimeSpan.FromSeconds(15), Color.FromArgb(150, 0, 0, 0),
                    $"LSPDFRActionHotkey v {version}", "by SteveOhByte", "has been loaded");
            }
        }
    }
}