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

        private Rect _windowRect = new Rect(100, 100, 450, 520);
        private int _currentTab = 0;
        private Vector2 _scrollPos = Vector2.zero;
        private GUI.WindowFunction _windowFunc;

        private bool _loopStates = false;

        private AI_Baby _cachedBaby;
        private AI_Granny _cachedGranny;
        private Eyes_Granny _cachedGrannyEyes;
        private AI_Grandpa _cachedGrandpa;

        private bool _babyCallGranny = false;
        private bool _forceBabyChase = false;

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

            GUI.skin.window.normal.textColor = Color.white;
            _windowRect = GUI.Window(0, _windowRect, _windowFunc, "<color=white><b>Issue's Hack Recode</b></color>");
        }

        private void DrawMenu(int windowID)
        {
            GUI.DragWindow(new Rect(0, 0, _windowRect.width, 20));

            _loopStates = GUILayout.Toggle(_loopStates, "Loop AI States (удерживать флаги каждый кадр)");
            GUILayout.Space(5);

            string[] tabs = { "Baby_AI", "Granny_AI", "Grandpa_AI" };
            _currentTab = GUILayout.Toolbar(_currentTab, tabs);

            _scrollPos = GUILayout.BeginScrollView(_scrollPos);
            GUILayout.BeginVertical();
            GUILayout.Space(10);

            switch (_currentTab)
            {
                case 0:
                    DrawBabyTab();
                    break;
                case 1:
                    DrawGrannyTab();
                    break;
                case 2:
                    DrawGrandpaTab();
                    break;
            }

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
        }

        private void DrawBabyTab()
        {
            GUILayout.Label("<b>Baby manipulation</b>");

            _babyCallGranny = GUILayout.Toggle(_babyCallGranny, "Call Granny");
            _forceBabyChase = GUILayout.Toggle(_forceBabyChase, "Force Baby Chase Player");

            GUILayout.Space(10);

            if (GUILayout.Button("Apply", GUILayout.Width(100)))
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

        private void DrawGrannyTab()
        {
            GUILayout.Label("<b>Granny manipulation</b>");

            _grannyAtDishes = GUILayout.Toggle(_grannyAtDishes, "Force Granny Be At Dishes");
            _grannyAtPiano = GUILayout.Toggle(_grannyAtPiano, "Force Granny Be At Piano");
            _forceGrannyChasingEyes = GUILayout.Toggle(_forceGrannyChasingEyes, "Force Granny Chasing Player (Eyes)");
            _grannyIsAngry = GUILayout.Toggle(_grannyIsAngry, "Force Granny Be Angry");
            _grannyIsChasing = GUILayout.Toggle(_grannyIsChasing, "Force Granny Chasing Player");
            _grannyIsDying = GUILayout.Toggle(_grannyIsDying, "Kill Granny");
            _grannyIsSearching = GUILayout.Toggle(_grannyIsSearching, "Force Granny Searching");
            _grannyPlacingTrap = GUILayout.Toggle(_grannyPlacingTrap, "Force Granny Drop BearTrap");

            GUILayout.Space(5);

            DrawTextField("Granny DoorDistance:", ref _grannyDoorDistanceStr);
            DrawTextField("Granny KillDistance:", ref _grannyKillDistanceStr);
            DrawTextField("Granny Eyes Color:", ref _grannyEyesColorStr);
            DrawTextField("Granny ViewRange:", ref _grannyViewRangeStr);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Granny RunSpeed / Anim:", GUILayout.Width(160));
            _grannyRunSpeedStr = GUILayout.TextField(_grannyRunSpeedStr, GUILayout.Width(50));
            _grannyRunAnimStr = GUILayout.TextField(_grannyRunAnimStr, GUILayout.Width(50));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Granny WalkSpeed / Anim:", GUILayout.Width(160));
            _grannyWalkSpeedStr = GUILayout.TextField(_grannyWalkSpeedStr, GUILayout.Width(50));
            _grannyWalkAnimStr = GUILayout.TextField(_grannyWalkAnimStr, GUILayout.Width(50));
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            if (GUILayout.Button("Apply", GUILayout.Width(100)))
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

        private void DrawGrandpaTab()
        {
            GUILayout.Label("<b>ded manipulation</b>");

            _dedAtCams = GUILayout.Toggle(_dedAtCams, "Force Ded Be in Cams");
            _dedAtRadio = GUILayout.Toggle(_dedAtRadio, "Force Ded Dance in Radio");
            _dedInSecurity = GUILayout.Toggle(_dedInSecurity, "Force Ded be in security");
            _dedIsAngry = GUILayout.Toggle(_dedIsAngry, "Force Ded be Angry at Player");
            _dedIsChasing = GUILayout.Toggle(_dedIsChasing, "Force Ded Chase Player");
            _dedIsDying = GUILayout.Toggle(_dedIsDying, "Kill Ded");
            _dedPlacingTrap = GUILayout.Toggle(_dedPlacingTrap, "Force Ded Drop Trap");
            _dedDroppingTraps = GUILayout.Toggle(_dedDroppingTraps, "Force Ded Dropping Trap's");

            GUILayout.Space(5);

            DrawTextField("Ded DoorDistance:", ref _dedDoorDistanceStr);
            DrawTextField("Ded KillDistance:", ref _dedKillDistanceStr);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Ded RunSpeed / Anim:", GUILayout.Width(160));
            _dedRunSpeedStr = GUILayout.TextField(_dedRunSpeedStr, GUILayout.Width(50));
            _dedRunAnimStr = GUILayout.TextField(_dedRunAnimStr, GUILayout.Width(50));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Ded WalkSpeed / Anim:", GUILayout.Width(160));
            _dedWalkSpeedStr = GUILayout.TextField(_dedWalkSpeedStr, GUILayout.Width(50));
            _dedWalkAnimStr = GUILayout.TextField(_dedWalkAnimStr, GUILayout.Width(50));
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            if (GUILayout.Button("Apply", GUILayout.Width(100)))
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

        private static void DrawTextField(string label, ref string value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(160));
            value = GUILayout.TextField(value, GUILayout.Width(80));
            GUILayout.EndHorizontal();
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
