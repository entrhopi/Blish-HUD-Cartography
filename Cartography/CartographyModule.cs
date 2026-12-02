using System.ComponentModel.Composition;
using System.Threading.Tasks;
using Blish_HUD.Modules;
using Blish_HUD.Modules.Managers;
using Blish_HUD.Settings;
using Microsoft.Xna.Framework;

namespace Cartography
{
    [Export(typeof(Module))]
    public class CartographyModule : Module
    {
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
        }

        // Load content and perform long-running initialization here.
        protected override async Task LoadAsync()
        {
        }

        // Run module logic each frame. Keep this fast to avoid blocking the Blish HUD loop.
        protected override void Update(GameTime gameTime)
        {
        }

        // Clean up any controls, textures, and events created by the module.
        protected override void Unload()
        {
        }
    }
}
