using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CrouchToggle
{
    public enum ExtraMode
    {
        Toggle,
        Hold
    }

    public enum GrabKey
    {
        RightButton,
        MiddleButton,
        MouseBack,
        MouseForward,
        LeftButton,
        F,
        G,
        H,
        R,
        X,
        V,
        B,
        LeftAlt,
        RightAlt
    }

    [BepInPlugin("muse.crouchtoggle", "CrouchToggle", "1.2.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<Key> ToggleKey;
        public static ConfigEntry<ExtraMode> Mode;
        public static bool Latched;
        public static bool ExtraHeld;
        internal static int DownPulseFrame = -1;
        internal static int UpPulseFrame = -1;

        public static ConfigEntry<bool> GrabToggleEnabled;
        public static ConfigEntry<GrabKey> GrabToggleKey;
        public static ConfigEntry<ExtraMode> GrabToggleMode;
        public static bool GrabLatched;
        public static bool GrabHeld;
        internal static int GrabDownPulseFrame = -1;
        internal static int GrabUpPulseFrame = -1;

        private FieldInfo _chatActiveField;
        private FieldInfo _chatInstanceField;

        private void Awake()
        {
            Enabled = Config.Bind("General", "Enabled", true, "Enable the extra crouch key.");
            ToggleKey = Config.Bind("Keys", "ToggleKey", Key.C, "Extra crouch key. The vanilla Crouch binding (left Ctrl) keeps whatever mode the game is set to; this key adds the other mode.");
            Mode = Config.Bind("Keys", "Mode", ExtraMode.Toggle, "How the extra key behaves: Toggle = press to latch crouch on/off. Hold = crouch only while physically held. Combine with the game's own Crouch hold/toggle setting for the vanilla key.");
            GrabToggleEnabled = Config.Bind("GrabToggle", "Enabled", true, "Enable the grab toggle key. ON by default; the key defaults to the middle mouse button, which the game does not use.");
            GrabToggleKey = Config.Bind("GrabToggle", "Key", GrabKey.MiddleButton, "Key that toggles grabbing on/off. Press once to keep holding the grabbed object without holding the mouse button; press again to release.");
            GrabToggleMode = Config.Bind("GrabToggle", "Mode", ExtraMode.Toggle, "How the grab key behaves: Toggle = press to latch grab on/off. Hold = grab only while the key is physically held.");
            new Harmony("muse.crouchtoggle").PatchAll();
            Logger.LogInfo("CrouchToggle loaded.");
        }

        private void Update()
        {
            UpdateCrouch();
            UpdateGrabToggle();
        }

        private void UpdateCrouch()
        {
            if (!Enabled.Value)
            {
                if (Latched)
                {
                    Latched = false;
                    UpPulseFrame = Time.frameCount;
                }
                ExtraHeld = false;
                return;
            }
            var kb = Keyboard.current;
            if (kb == null) return;
            var control = kb[ToggleKey.Value];
            if (control == null) return;
            if (Mode.Value == ExtraMode.Hold)
            {
                bool held = control.isPressed;
                if (held == ExtraHeld) return;
                if (ChatIsActive() && held) return;
                ExtraHeld = held;
                if (held) DownPulseFrame = Time.frameCount;
                else UpPulseFrame = Time.frameCount;
                return;
            }
            if (!control.wasPressedThisFrame) return;
            if (ChatIsActive()) return;
            Latched = !Latched;
            if (Latched) DownPulseFrame = Time.frameCount;
            else UpPulseFrame = Time.frameCount;
        }

        private void UpdateGrabToggle()
        {
            if (!GrabToggleEnabled.Value)
            {
                if (GrabLatched || GrabHeld)
                {
                    GrabLatched = false;
                    GrabHeld = false;
                    GrabUpPulseFrame = Time.frameCount;
                }
                return;
            }
            if (GrabToggleMode.Value == ExtraMode.Hold)
            {
                bool held = GrabKeyIsPressed(GrabToggleKey.Value);
                if (held == GrabHeld) return;
                if (ChatIsActive())
                {
                    if (GrabHeld)
                    {
                        GrabHeld = false;
                        GrabUpPulseFrame = Time.frameCount;
                    }
                    return;
                }
                GrabHeld = held;
                if (held) GrabDownPulseFrame = Time.frameCount;
                else GrabUpPulseFrame = Time.frameCount;
                return;
            }
            if (GrabHeld)
            {
                GrabHeld = false;
                GrabUpPulseFrame = Time.frameCount;
            }
            if (!GrabKeyPressedThisFrame(GrabToggleKey.Value)) return;
            if (ChatIsActive()) return;
            GrabLatched = !GrabLatched;
            if (GrabLatched) GrabDownPulseFrame = Time.frameCount;
            else GrabUpPulseFrame = Time.frameCount;
        }

        private static bool GrabKeyIsPressed(GrabKey key)
        {
            switch (key)
            {
                case GrabKey.RightButton:
                    return Mouse.current != null && Mouse.current.rightButton.isPressed;
                case GrabKey.MiddleButton:
                    return Mouse.current != null && Mouse.current.middleButton.isPressed;
                case GrabKey.LeftButton:
                    return Mouse.current != null && Mouse.current.leftButton.isPressed;
                case GrabKey.MouseBack:
                    return Mouse.current != null && Mouse.current.backButton.isPressed;
                case GrabKey.MouseForward:
                    return Mouse.current != null && Mouse.current.forwardButton.isPressed;
                default:
                    var kb = Keyboard.current;
                    if (kb == null) return false;
                    Key k;
                    if (!System.Enum.TryParse(key.ToString(), out k)) return false;
                    var control = kb[k];
                    return control != null && control.isPressed;
            }
        }

        private static bool GrabKeyPressedThisFrame(GrabKey key)
        {
            switch (key)
            {
                case GrabKey.RightButton:
                    return Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
                case GrabKey.MiddleButton:
                    return Mouse.current != null && Mouse.current.middleButton.wasPressedThisFrame;
                case GrabKey.LeftButton:
                    return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                case GrabKey.MouseBack:
                    return Mouse.current != null && Mouse.current.backButton.wasPressedThisFrame;
                case GrabKey.MouseForward:
                    return Mouse.current != null && Mouse.current.forwardButton.wasPressedThisFrame;
                default:
                    var kb = Keyboard.current;
                    if (kb == null) return false;
                    Key k;
                    if (!System.Enum.TryParse(key.ToString(), out k)) return false;
                    var control = kb[k];
                    return control != null && control.wasPressedThisFrame;
            }
        }

        private bool ChatIsActive()
        {
            try
            {
                if (_chatInstanceField == null) _chatInstanceField = AccessTools.Field(typeof(ChatManager), "instance");
                if (_chatActiveField == null) _chatActiveField = AccessTools.Field(typeof(ChatManager), "chatActive");
                if (_chatInstanceField == null || _chatActiveField == null) return false;
                var inst = _chatInstanceField.GetValue(null);
                if (inst == null) return false;
                return (bool)_chatActiveField.GetValue(inst);
            }
            catch
            {
                return false;
            }
        }
    }

    [HarmonyPatch(typeof(InputManager), "KeyHold")]
    public static class KeyHoldPatch
    {
        private static void Postfix(object __0, ref bool __result)
        {
            if (__result) return;
            if (!(__0 is InputKey)) return;
            InputKey key = (InputKey)__0;
            if (key == InputKey.Crouch && (Plugin.Latched || Plugin.ExtraHeld))
                __result = true;
            else if (key == InputKey.Grab && (Plugin.GrabLatched || Plugin.GrabHeld))
                __result = true;
        }
    }

    [HarmonyPatch(typeof(InputManager), "KeyDown")]
    public static class KeyDownPatch
    {
        private static void Postfix(object __0, ref bool __result)
        {
            if (__result) return;
            if (!(__0 is InputKey)) return;
            InputKey key = (InputKey)__0;
            if (key == InputKey.Crouch && Time.frameCount == Plugin.DownPulseFrame)
                __result = true;
            else if (key == InputKey.Grab && Time.frameCount == Plugin.GrabDownPulseFrame)
                __result = true;
        }
    }

    [HarmonyPatch(typeof(InputManager), "KeyUp")]
    public static class KeyUpPatch
    {
        private static void Postfix(object __0, ref bool __result)
        {
            if (__result) return;
            if (!(__0 is InputKey)) return;
            InputKey key = (InputKey)__0;
            if (key == InputKey.Crouch && Time.frameCount == Plugin.UpPulseFrame)
                __result = true;
            else if (key == InputKey.Grab && Time.frameCount == Plugin.GrabUpPulseFrame)
                __result = true;
        }
    }
}
