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
        public override string Author { get { return "DittNamn"; } }
        public override Version Version { get { return new Version(1, 1, 0); } }

        private CustomEventHandler<InteractingDoorEventArgs> _doorHandler;
        private CustomEventHandler<InteractingLockerEventArgs> _lockerHandler;

        public override void OnEnabled()
        {
            _doorHandler = new CustomEventHandler<InteractingDoorEventArgs>(OnInteractingDoor);
            _lockerHandler = new CustomEventHandler<InteractingLockerEventArgs>(OnInteractingLocker);

            Exiled.Events.Handlers.Player.InteractingDoor += _doorHandler;
            Exiled.Events.Handlers.Player.InteractingLocker += _lockerHandler;
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.InteractingDoor -= _doorHandler;
            Exiled.Events.Handlers.Player.InteractingLocker -= _lockerHandler;
            base.OnDisabled();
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
