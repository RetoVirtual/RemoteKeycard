using System;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;

namespace RemoteKeycard
{
    public class Plugin : Plugin<Config>
    {
        public override string Name { get { return "RemoteKeycard"; } }
        public override string Author { get { return "Reto Virtual (BillyDman)"; } }
        public override Version Version { get { return new Version(1, 2, 0); } }

        private CustomEventHandler<InteractingDoorEventArgs> _doorHandler;
        private CustomEventHandler<InteractingLockerEventArgs> _lockerHandler;
        private CustomEventHandler<UnlockingGeneratorEventArgs> _generatorHandler;

        public override void OnEnabled()
        {
            _doorHandler = new CustomEventHandler<InteractingDoorEventArgs>(OnInteractingDoor);
            _lockerHandler = new CustomEventHandler<InteractingLockerEventArgs>(OnInteractingLocker);
            _generatorHandler = new CustomEventHandler<UnlockingGeneratorEventArgs>(OnUnlockingGenerator);

            Exiled.Events.Handlers.Player.InteractingDoor += _doorHandler;
            Exiled.Events.Handlers.Player.InteractingLocker += _lockerHandler;
            Exiled.Events.Handlers.Player.UnlockingGenerator += _generatorHandler;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.InteractingDoor -= _doorHandler;
            Exiled.Events.Handlers.Player.InteractingLocker -= _lockerHandler;
            Exiled.Events.Handlers.Player.UnlockingGenerator -= _generatorHandler;

            base.OnDisabled();
        }

        private string FormatCardName(ItemType type)
        {
            switch (type)
            {
                case ItemType.KeycardJanitor: return "Janitor Keycard";
                case ItemType.KeycardScientist: return "Scientist Keycard";
                case ItemType.KeycardResearchCoordinator: return "Research Supervisor Keycard";
                case ItemType.KeycardZoneManager: return "Zone Manager Keycard";
                case ItemType.KeycardGuard: return "Guard Keycard";
                case ItemType.KeycardMTFPrivate: return "MTF Private Keycard";
                case ItemType.KeycardContainmentEngineer: return "Containment Engineer Keycard";
                case ItemType.KeycardMTFOperative: return "MTF Operative Keycard";
                case ItemType.KeycardMTFCaptain: return "MTF Captain Keycard";
                case ItemType.KeycardFacilityManager: return "Facility Manager Keycard";
                case ItemType.KeycardChaosInsurgency: return "Chaos Insurgency Access Device";
                case ItemType.KeycardO5: return "O5-Level Keycard";
                default: return type.ToString();
            }
        }

        private void ShowActionHint(Player player, string action, string target, string cardName)
        {
            string color = action == "Unlocked" ? "#00FF7F" : "#FF4500";
            string text = "\n\n<size=16><b><color=#FFD700>Reto-Virtual / RemoteKeycard</color></b></size>\n" +
                          "<size=20><color=" + color + "><b>" + action + " " + target + "</b></color> <color=#CCCCCC>(" + cardName + ")</color></size>";
            player.ShowHint(text, 3f);
        }

        private void OnInteractingDoor(InteractingDoorEventArgs ev)
        {
            if (ev.IsAllowed || ev.Player == null || ev.Door == null)
                return;

            foreach (Item item in ev.Player.Items)
            {
                Keycard keycard = item as Keycard;
                if (keycard != null && (keycard.Permissions & ev.Door.KeycardPermissions) != 0)
                {
                    ev.IsAllowed = true;
                    string action = ev.Door.IsOpen ? "Locked" : "Unlocked";
                    ShowActionHint(ev.Player, action, "door", FormatCardName(keycard.Type));
                    return;
                }
            }
        }

        private void OnInteractingLocker(InteractingLockerEventArgs ev)
        {
            if (ev.IsAllowed || ev.Player == null || ev.InteractingChamber == null)
                return;

            foreach (Item item in ev.Player.Items)
            {
                Keycard keycard = item as Keycard;
                if (keycard != null && (keycard.Permissions & ev.InteractingChamber.RequiredPermissions) != 0)
                {
                    ev.IsAllowed = true;
                    string action = ev.InteractingChamber.IsOpen ? "Locked" : "Unlocked";
                    ShowActionHint(ev.Player, action, "locker", FormatCardName(keycard.Type));
                    return;
                }
            }
        }

        private void OnUnlockingGenerator(UnlockingGeneratorEventArgs ev)
        {
            if (ev.IsAllowed || ev.Player == null || ev.Generator == null)
                return;

            foreach (Item item in ev.Player.Items)
            {
                Keycard keycard = item as Keycard;
                if (keycard != null && (keycard.Permissions & ev.Generator.KeycardPermissions) != 0)
                {
                    ev.IsAllowed = true;
                    ShowActionHint(ev.Player, "Unlocked", "generator", FormatCardName(keycard.Type));
                    return;
                }
            }
        }
    }

    public class Config : Exiled.API.Interfaces.IConfig
    {
        private bool _isEnabled = true;
        private bool _debug = false;

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set { _isEnabled = value; }
        }

        public bool Debug
        {
            get { return _debug; }
            set { _debug = value; }
        }
    }
}
