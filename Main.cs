using System;
using System.Globalization;
using MelonLoader;
using UnityEngine;
using Il2Cpp;
using Il2CppInterop.Runtime;
using HarmonyLib;

[assembly: MelonInfo(typeof(L0LeRModMenu.MainMod), "Issue Hack Recoded", "1.0.0", "Sealeen")]
[assembly: MelonGame(null, null)]

namespace L0LeRModMenu
{
    public class MainMod : MelonMod
    {
        public static bool IsMenuOpen { get; private set; } = false;

        private Rect _windowRect = new Rect(100, 100, 450, 530);
        private int _currentTab = 0;
        private GUI.WindowFunction _windowFunc;

        private bool _loopStates = false;

        private AI_Baby _cachedBaby;
        private AI_Granny _cachedGranny;
        private Eyes_Granny _cachedGrannyEyes;
        private AI_Grandpa _cachedGrandpa;

        // Baby
        private bool _babyCallGranny = false;
        private bool _forceBabyChase = false;

        // Granny
        private bool _grannyAtDishes = false;
        private bool _grannyAtPiano = false;
        private string _grannyDoorDistanceStr = "3.0";
        private string _grannyKillDistanceStr = "1.5";
        private string _grannyEyesColorStr = "#FF0000";
        private bool _forceGrannyChasingEyes = false;
        private string _grannyViewRangeStr = "40.0";
        private bool _grannyIsAngry = false;
        private bool _grannyIsChasing = false;
        private bool _grannyIsDying = false;
        private bool _grannyIsSearching = false;
        private bool _grannyPlacingTrap = false;
        private string _grannyRunAnimStr = "1.0";
        private string _grannyRunSpeedStr = "4.5";
        private string _grannyWalkAnimStr = "1.0";
        private string _grannyWalkSpeedStr = "2.0";

        // Grandpa
        private bool _dedAtCams = false;
        private bool _dedAtRadio = false;
        private string _dedKillDistanceStr = "1.5";
        private string _dedDoorDistanceStr = "3.0";
        private bool _dedInSecurity = false;
        private bool _dedIsAngry = false;
        private bool _dedIsChasing = false;
        private bool _dedIsDying = false;
        private bool _dedPlacingTrap = false;
        private string _dedRunAnimStr = "1.0";
        private string _dedRunSpeedStr = "4.0";
        private bool _dedDroppingTraps = false;
        private string _dedWalkAnimStr = "1.0";
        private string _dedWalkSpeedStr = "1.8";

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.Insert))
            {
                IsMenuOpen = !IsMenuOpen;
                Cursor.lockState = IsMenuOpen ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = IsMenuOpen;
            }

            if (IsMenuOpen)
            {
                if (Cursor.lockState != CursorLockMode.None)
                    Cursor.lockState = CursorLockMode.None;
                if (!Cursor.visible)
                    Cursor.visible = true;
            }

            if (_loopStates)
            {
                ApplyBabyStates();
                ApplyGrannyStates();
                ApplyGrandpaStates();
            }
        }

        public override void OnGUI()
        {
            if (!IsMenuOpen) return;

            if (_windowFunc == null)
            {
                _windowFunc = DelegateSupport.ConvertDelegate<GUI.WindowFunction>(new Action<int>(DrawMenu));
            }

            _windowRect = GUI.Window(0, _windowRect, _windowFunc, "Issue's Hack Recode");
        }

        private void DrawMenu(int windowID)
        {
            GUI.DragWindow(new Rect(0, 0, _windowRect.width, 20));

            float y = 25f;

            _loopStates = GUI.Toggle(new Rect(15, y, 420, 22), _loopStates, "Loop AI States (удерживать флаги каждый кадр)");
            y += 28f;

            if (GUI.Button(new Rect(15, y, 135, 25), _currentTab == 0 ? "[ Baby_AI ]" : "Baby_AI"))
                _currentTab = 0;
            if (GUI.Button(new Rect(157, y, 135, 25), _currentTab == 1 ? "[ Granny_AI ]" : "Granny_AI"))
                _currentTab = 1;
            if (GUI.Button(new Rect(300, y, 135, 25), _currentTab == 2 ? "[ Grandpa_AI ]" : "Grandpa_AI"))
                _currentTab = 2;

            y += 35f;

            switch (_currentTab)
            {
                case 0:
                    DrawBabyTab(y);
                    break;
                case 1:
                    DrawGrannyTab(y);
                    break;
                case 2:
                    DrawGrandpaTab(y);
                    break;
            }
        }

        private void DrawBabyTab(float y)
        {
            GUI.Label(new Rect(15, y, 420, 22), "Baby manipulation");
            y += 26f;

            _babyCallGranny = GUI.Toggle(new Rect(15, y, 420, 22), _babyCallGranny, "Call Granny");
            y += 24f;
            _forceBabyChase = GUI.Toggle(new Rect(15, y, 420, 22), _forceBabyChase, "Force Baby Chase Player");
            y += 34f;

            if (GUI.Button(new Rect(15, y, 110, 28), "Apply"))
            {
                _cachedBaby = UnityEngine.Object.FindObjectOfType<AI_Baby>();
                if (_cachedBaby != null)
                {
                    ApplyBabyStates();
                    MelonLogger.Msg("Baby pop");
                }
                else
                {
                    MelonLogger.Warning("AI_Baby not found on scene!");
                }
            }
        }

        private void DrawGrannyTab(float y)
        {
            GUI.Label(new Rect(15, y, 420, 22), "Granny manipulation");
            y += 24f;

            _grannyAtDishes = GUI.Toggle(new Rect(15, y, 420, 22), _grannyAtDishes, "Force Granny Be At Dishes"); y += 24f;
            _grannyAtPiano = GUI.Toggle(new Rect(15, y, 420, 22), _grannyAtPiano, "Force Granny Be At Piano"); y += 24f;
            _forceGrannyChasingEyes = GUI.Toggle(new Rect(15, y, 420, 22), _forceGrannyChasingEyes, "Force Granny Chasing Player (Eyes)"); y += 24f;
            _grannyIsAngry = GUI.Toggle(new Rect(15, y, 420, 22), _grannyIsAngry, "Force Granny Be Angry"); y += 24f;
            _grannyIsChasing = GUI.Toggle(new Rect(15, y, 420, 22), _grannyIsChasing, "Force Granny Chasing Player"); y += 24f;
            _grannyIsDying = GUI.Toggle(new Rect(15, y, 420, 22), _grannyIsDying, "Kill Granny"); y += 24f;
            _grannyIsSearching = GUI.Toggle(new Rect(15, y, 420, 22), _grannyIsSearching, "Force Granny Searching"); y += 24f;
            _grannyPlacingTrap = GUI.Toggle(new Rect(15, y, 420, 22), _grannyPlacingTrap, "Force Granny Drop BearTrap"); y += 28f;

            DrawTextField(ref y, "Granny DoorDistance:", ref _grannyDoorDistanceStr);
            DrawTextField(ref y, "Granny KillDistance:", ref _grannyKillDistanceStr);
            DrawTextField(ref y, "Granny Eyes Color:", ref _grannyEyesColorStr);
            DrawTextField(ref y, "Granny ViewRange:", ref _grannyViewRangeStr);

            DrawDoubleTextField(ref y, "Granny RunSpeed / Anim:", ref _grannyRunSpeedStr, ref _grannyRunAnimStr);
            DrawDoubleTextField(ref y, "Granny WalkSpeed / Anim:", ref _grannyWalkSpeedStr, ref _grannyWalkAnimStr);

            y += 8f;

            if (GUI.Button(new Rect(15, y, 110, 28), "Apply"))
            {
                _cachedGranny = UnityEngine.Object.FindObjectOfType<AI_Granny>();
                _cachedGrannyEyes = UnityEngine.Object.FindObjectOfType<Eyes_Granny>();

                if (_cachedGranny != null)
                {
                    ApplyGrannyStates();

                    if (TryParseFloat(_grannyDoorDistanceStr, out float doorDist)) _cachedGranny.DoorDistance = doorDist;
                    if (TryParseFloat(_grannyKillDistanceStr, out float killDist)) _cachedGranny.DistanceJumpscare = killDist;
                    if (TryParseFloat(_grannyRunAnimStr, out float runAnim)) _cachedGranny.Run_Anim = runAnim;
                    if (TryParseFloat(_grannyRunSpeedStr, out float runSpeed)) _cachedGranny.Run_Speed = runSpeed;
                    if (TryParseFloat(_grannyWalkAnimStr, out float walkAnim)) _cachedGranny.Walk_Anim = walkAnim;
                    if (TryParseFloat(_grannyWalkSpeedStr, out float walkSpeed)) _cachedGranny.Walk_Speed = walkSpeed;

                    if (_cachedGrannyEyes != null)
                    {
                        if (TryParseFloat(_grannyViewRangeStr, out float viewRange)) _cachedGrannyEyes.ViewRange = viewRange;
                    }

                    MelonLogger.Msg("granny pop");
                }
                else
                {
                    MelonLogger.Warning("AI_Granny not found on scene!");
                }
            }
        }

        private void DrawGrandpaTab(float y)
        {
            GUI.Label(new Rect(15, y, 420, 22), "ded manipulation");
            y += 24f;

            _dedAtCams = GUI.Toggle(new Rect(15, y, 420, 22), _dedAtCams, "Force Ded Be in Cams"); y += 24f;
            _dedAtRadio = GUI.Toggle(new Rect(15, y, 420, 22), _dedAtRadio, "Force Ded Dance in Radio"); y += 24f;
            _dedInSecurity = GUI.Toggle(new Rect(15, y, 420, 22), _dedInSecurity, "Force Ded be in security"); y += 24f;
            _dedIsAngry = GUI.Toggle(new Rect(15, y, 420, 22), _dedIsAngry, "Force Ded be Angry at Player"); y += 24f;
            _dedIsChasing = GUI.Toggle(new Rect(15, y, 420, 22), _dedIsChasing, "Force Ded Chase Player"); y += 24f;
            _dedIsDying = GUI.Toggle(new Rect(15, y, 420, 22), _dedIsDying, "Kill Ded"); y += 24f;
            _dedPlacingTrap = GUI.Toggle(new Rect(15, y, 420, 22), _dedPlacingTrap, "Force Ded Drop Trap"); y += 24f;
            _dedDroppingTraps = GUI.Toggle(new Rect(15, y, 420, 22), _dedDroppingTraps, "Force Ded Dropping Trap's"); y += 28f;

            DrawTextField(ref y, "Ded DoorDistance:", ref _dedDoorDistanceStr);
            DrawTextField(ref y, "Ded KillDistance:", ref _dedKillDistanceStr);

            DrawDoubleTextField(ref y, "Ded RunSpeed / Anim:", ref _dedRunSpeedStr, ref _dedRunAnimStr);
            DrawDoubleTextField(ref y, "Ded WalkSpeed / Anim:", ref _dedWalkSpeedStr, ref _dedWalkAnimStr);

            y += 8f;

            if (GUI.Button(new Rect(15, y, 110, 28), "Apply"))
            {
                _cachedGrandpa = UnityEngine.Object.FindObjectOfType<AI_Grandpa>();
                if (_cachedGrandpa != null)
                {
                    ApplyGrandpaStates();

                    if (TryParseFloat(_dedDoorDistanceStr, out float doorDist)) _cachedGrandpa.DoorDistance = doorDist;
                    if (TryParseFloat(_dedKillDistanceStr, out float killDist)) _cachedGrandpa.DistanceJumpscare = killDist;
                    if (TryParseFloat(_dedRunAnimStr, out float runAnim)) _cachedGrandpa.Run_Anim = runAnim;
                    if (TryParseFloat(_dedRunSpeedStr, out float runSpeed)) _cachedGrandpa.Run_Speed = runSpeed;
                    if (TryParseFloat(_dedWalkAnimStr, out float walkAnim)) _cachedGrandpa.Walk_Anim = walkAnim;
                    if (TryParseFloat(_dedWalkSpeedStr, out float walkSpeed)) _cachedGrandpa.Walk_Speed = walkSpeed;

                    MelonLogger.Msg("ded pop");
                }
                else
                {
                    MelonLogger.Warning("AI_Grandpa not found on scene!");
                }
            }
        }

        private static void DrawTextField(ref float y, string label, ref string value)
        {
            GUI.Label(new Rect(15, y, 175, 22), label);
            value = GUI.TextField(new Rect(195, y, 90, 22), value);
            y += 26f;
        }

        private static void DrawDoubleTextField(ref float y, string label, ref string value1, ref string value2)
        {
            GUI.Label(new Rect(15, y, 175, 22), label);
            value1 = GUI.TextField(new Rect(195, y, 55, 22), value1);
            value2 = GUI.TextField(new Rect(258, y, 55, 22), value2);
            y += 26f;
        }

        private void ApplyBabyStates()
        {
            if (_cachedBaby == null) return;
            _cachedBaby.CalledGranny = _babyCallGranny;
            _cachedBaby.Chasing = _forceBabyChase;
        }

        private void ApplyGrannyStates()
        {
            if (_cachedGranny != null)
            {
                _cachedGranny.AtDishes = _grannyAtDishes;
                _cachedGranny.AtPiano = _grannyAtPiano;
                _cachedGranny.IsAngry = _grannyIsAngry;
                _cachedGranny.IsChasing = _grannyIsChasing;
                _cachedGranny.IsDying = _grannyIsDying;
                _cachedGranny.IsSearching = _grannyIsSearching;
                _cachedGranny.PlacingTrap = _grannyPlacingTrap;
            }

            if (_cachedGrannyEyes != null)
            {
                _cachedGrannyEyes.PlayerSpotted = _forceGrannyChasingEyes;
            }
        }

        private void ApplyGrandpaStates()
        {
            if (_cachedGrandpa == null) return;
            _cachedGrandpa.AtCams = _dedAtCams;
            _cachedGrandpa.AtRadio = _dedAtRadio;
            _cachedGrandpa.InSecurityRoom = _dedInSecurity;
            _cachedGrandpa.IsAngry = _dedIsAngry;
            _cachedGrandpa.IsChasing = _dedIsChasing;
            _cachedGrandpa.IsDying = _dedIsDying;
            _cachedGrandpa.PlacingTrap = _dedPlacingTrap;
            _cachedGrandpa.TrapPregnant = _dedDroppingTraps;
        }

        private static bool TryParseFloat(string s, out float result)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                result = 0f;
                return false;
            }

            return float.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }
    }

    [HarmonyPatch(typeof(Input), nameof(Input.GetAxis))]
    internal static class Patch_Input_GetAxis
    {
        private static bool Prefix(string axisName, ref float __result)
        {
            if (MainMod.IsMenuOpen && (axisName == "Mouse X" || axisName == "Mouse Y"))
            {
                __result = 0f;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Input), nameof(Input.GetAxisRaw))]
    internal static class Patch_Input_GetAxisRaw
    {
        private static bool Prefix(string axisName, ref float __result)
        {
            if (MainMod.IsMenuOpen && (axisName == "Mouse X" || axisName == "Mouse Y"))
            {
                __result = 0f;
                return false;
            }
            return true;
        }
    }
}
