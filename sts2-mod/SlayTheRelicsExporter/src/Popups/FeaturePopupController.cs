using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Runs;

namespace SlayTheRelicsExporter.Popups;

internal static class FeaturePopupController
{
    private static readonly FeaturePopupQueue Queue = FeaturePopupQueue.CreateDefault();
    private static NGenericPopup? _activePopup;
    private static bool _checkScheduled;

    public static void ScheduleTryShowNext()
    {
        if (_checkScheduled)
            return;

        _checkScheduled = true;
        Callable.From(TryShowNextPendingPopup).CallDeferred();
    }

    private static void TryShowNextPendingPopup()
    {
        _checkScheduled = false;

        try
        {
            if (_activePopup != null && GodotObject.IsInstanceValid(_activePopup) && _activePopup.IsInsideTree())
                return;

            _activePopup = null;

            var config = SlayTheRelicsExporterMod.CurrentConfig;
            var next = Queue.GetNextUnseen(config);
            if (config == null || next == null)
                return;

            var mainMenu = NGame.Instance?.MainMenu;
            if (mainMenu == null || !GodotObject.IsInstanceValid(mainMenu) || !mainMenu.IsInsideTree())
                return;

            if (RunManager.Instance.IsInProgress)
                return;

            if (mainMenu.SubmenuStack?.Peek() != null)
                return;

            var modalContainer = NModalContainer.Instance;
            if (modalContainer == null || !GodotObject.IsInstanceValid(modalContainer) || !modalContainer.IsNodeReady())
                return;

            if (modalContainer.OpenModal != null)
                return;

            var popup = NGenericPopup.Create();
            if (popup == null)
                return;

            NVerticalPopup? verticalPopup = null;
            try
            {
                modalContainer.Add(popup);
                if (!ReferenceEquals(modalContainer.OpenModal, popup))
                {
                    popup.QueueFreeSafely();
                    return;
                }

                _activePopup = popup;
                verticalPopup = popup.GetNode<NVerticalPopup>("VerticalPopup");
                verticalPopup.SetText(next.Title, next.Body);

                bool resolved = false;
                void HandleChoice(bool accepted)
                {
                    if (resolved)
                        return;
                    resolved = true;

                    _activePopup = null;
                    Queue.Resolve(SlayTheRelicsExporterMod.CurrentConfig ?? config, next, accepted);
                    SlayTheRelicsExporterMod.NotifySettingsChanged();
                }

                verticalPopup.InitYesButton(
                    new LocString("main_menu_ui", "GENERIC_POPUP.confirm"),
                    _ => HandleChoice(true));
                verticalPopup.InitNoButton(
                    new LocString("main_menu_ui", "GENERIC_POPUP.cancel"),
                    _ => HandleChoice(false));
            }
            catch (Exception ex)
            {
                Log.Error($"[SlayTheRelicsExporter] Failed to configure feature popup '{next.Id}': {ex}");
                _activePopup = null;
                modalContainer.ClearIfOpen(popup);
                if (GodotObject.IsInstanceValid(popup))
                {
                    popup.QueueFreeSafely();
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[SlayTheRelicsExporter] Error checking feature popups: {ex}");
        }
    }

    [HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
    private static class MainMenuReadyPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => ScheduleTryShowNext();
    }

    [HarmonyPatch(typeof(NModalContainer), nameof(NModalContainer.Clear))]
    private static class ModalContainerClearPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => ScheduleTryShowNext();
    }

    [HarmonyPatch(typeof(NSubmenuStack), nameof(NSubmenuStack.Pop))]
    private static class SubmenuStackPopPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => ScheduleTryShowNext();
    }
}
