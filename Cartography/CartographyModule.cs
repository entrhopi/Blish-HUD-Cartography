using System;
using System.ComponentModel.Composition;
using System.Threading.Tasks;
using Blish_HUD;
using Blish_HUD.Controls;
using Blish_HUD.Input;
using Blish_HUD.Modules;
using Blish_HUD.Modules.Managers;
using Blish_HUD.Settings;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Cartography
{
    [Export(typeof(Module))]
    public class CartographyModule : Module
    {
        private static readonly Logger Logger = Logger.GetLogger<CartographyModule>();

        internal SettingsManager SettingsManager => this.ModuleParameters.SettingsManager;
        internal ContentsManager ContentsManager => this.ModuleParameters.ContentsManager;
        internal DirectoriesManager DirectoriesManager => this.ModuleParameters.DirectoriesManager;
        internal Gw2ApiManager Gw2ApiManager => this.ModuleParameters.Gw2ApiManager;

        [ImportingConstructor]
        public CartographyModule([Import("ModuleParameters")] ModuleParameters moduleParameters) : base(moduleParameters)
        {
        }

        // Define settings that persist between Blish HUD and module updates.
        protected override void DefineSettings(SettingCollection settings)
        {
            _placeMarkerKeybind = settings.DefineSetting(
                "PlaceMarker",
                new KeyBinding(ModifierKeys.Ctrl | ModifierKeys.Shift, Keys.P),
                () => "Place marker",
                () => "Places a marker at your current location.");

            _placeMarkerKeybind.Value.Enabled = true;
            _placeMarkerKeybind.Value.Activated += OnPlaceMarkerActivated;
        }

        private void OnPlaceMarkerActivated(object sender, EventArgs e)
        {
            var position = GameService.Gw2Mumble.PlayerCharacter.Position;
            int mapId = GameService.Gw2Mumble.CurrentMap.Id;

            if (PathingBridge.TryAddMarker(position, mapId, out string error))
            {
                Logger.Debug("Placed a marker at {position} on map {mapId}.", position, mapId);
                ScreenNotification.ShowNotification("Marker placed.");
            }
            else
            {
                Logger.Warn("Unable to place a marker: {error}", error);
                ScreenNotification.ShowNotification($"Unable to place marker: {error}", ScreenNotification.NotificationType.Warning);
            }
        }

        // Load content and perform long-running initialization here.
        protected override Task LoadAsync()
        {
            _cornerIconTexture = ContentsManager.GetTexture("corner-icon.png");

            _cornerIcon = new CornerIcon()
            {
                Icon = _cornerIconTexture,
                BasicTooltipText = Name,
                Parent = GameService.Graphics.SpriteScreen
            };

            return Task.CompletedTask;
        }

        // Run module logic each frame. Keep this fast to avoid blocking the Blish HUD loop.
        protected override void Update(GameTime gameTime)
        {
        }

        // Clean up any controls, textures, and events created by the module.
        protected override void Unload()
        {
            if (_placeMarkerKeybind != null) {
                _placeMarkerKeybind.Value.Activated -= OnPlaceMarkerActivated;
                _placeMarkerKeybind.Value.Enabled = false;
            }

            _cornerIcon?.Dispose();
            _cornerIconTexture?.Dispose();
        }

        private SettingEntry<KeyBinding> _placeMarkerKeybind;
        private Texture2D _cornerIconTexture;
        private CornerIcon _cornerIcon;
    }
}
