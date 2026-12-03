using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Blish_HUD;
using Microsoft.Xna.Framework;

namespace Cartography
{
    /// <summary>
    /// Adds live markers to the Pathing module. Pathing does not publish a supported
    /// API for this, so the types are resolved at runtime from the Pathing/TmfLib
    /// assemblies that are already loaded.
    /// </summary>
    internal static class PathingBridge
    {
        private const string PathingNamespace = "bh.community.pathing";
        private const string MarkerCategory   = "Cartography";

        private static readonly Logger Logger = Logger.GetLogger(typeof(PathingBridge));

        public static bool TryAddMarker(Vector3 position, int mapId, out string error)
        {
            error = null;

            try
            {
                var pathingModule = GameService.Module.Modules
                    .FirstOrDefault(module => string.Equals(module.Manifest.Namespace, PathingNamespace, StringComparison.OrdinalIgnoreCase))
                    ?.ModuleInstance;

                if (pathingModule == null)
                {
                    error = "Pathing is not loaded.";
                    return false;
                }

                var packInitiator = GetProperty(pathingModule, "PackInitiator");
                var packState = GetProperty(packInitiator, "PackState");
                var rootCategory = GetProperty(packState, "RootCategory");

                if (packState == null || rootCategory == null)
                {
                    error = "Pathing is not ready yet.";
                    return false;
                }

                var initPointOfInterest = packState.GetType()
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(method => method.Name == "InitPointOfInterest" && method.GetParameters().Length == 1);

                if (initPointOfInterest == null)
                {
                    error = "This version of Pathing does not support adding markers.";
                    return false;
                }

                var pointOfInterestType = initPointOfInterest.GetParameters()[0].ParameterType;
                var tmfAssembly = pointOfInterestType.Assembly;

                var attributes = CreateAttributes(tmfAssembly, position, mapId);
                var resourceManager = CreateResourceManager(tmfAssembly);
                var markerType = Enum.Parse(tmfAssembly.GetType("TmfLib.Pathable.PointOfInterestType", true), "Marker");

                var pointOfInterestCtor = pointOfInterestType.GetConstructor(new[]
                {
                    tmfAssembly.GetType("TmfLib.IPackResourceManager", true),
                    tmfAssembly.GetType("TmfLib.Pathable.PointOfInterestType", true),
                    tmfAssembly.GetType("TmfLib.Prototype.AttributeCollection", true),
                    tmfAssembly.GetType("TmfLib.Pathable.PathingCategory", true)
                });

                var pointOfInterest = pointOfInterestCtor.Invoke(new[] { resourceManager, markerType, attributes, rootCategory });

                initPointOfInterest.Invoke(packState, new[] { pointOfInterest });
                return true;
            }
            catch (TargetInvocationException ex)
            {
                Logger.Warn(ex.InnerException ?? ex, "Failed to add a marker through Pathing.");
                error = (ex.InnerException ?? ex).Message;
                return false;
            }
            catch (Exception ex)
            {
                Logger.Warn(ex, "Failed to add a marker through Pathing.");
                error = ex.Message;
                return false;
            }
        }

        private static object CreateAttributes(Assembly tmfAssembly, Vector3 position, int mapId)
        {
            var attributeCollectionType = tmfAssembly.GetType("TmfLib.Prototype.AttributeCollection", true);
            var attributes = Activator.CreateInstance(attributeCollectionType);
            var addOrUpdate = attributeCollectionType.GetMethod("AddOrUpdateAttribute", new[] { typeof(string), typeof(string) });

            void Add(string name, string value) => addOrUpdate.Invoke(attributes, new object[] { name, value });

            Add("type", MarkerCategory);
            Add("mapid", mapId.ToString(CultureInfo.InvariantCulture));
            Add("xpos", position.X.ToString(CultureInfo.InvariantCulture));
            Add("ypos", position.Z.ToString(CultureInfo.InvariantCulture));
            Add("zpos", position.Y.ToString(CultureInfo.InvariantCulture));
            Add("guid", Guid.NewGuid().ToString());
            Add("tip-name", "Cartography Marker");

            return attributes;
        }

        private static object CreateResourceManager(Assembly tmfAssembly)
        {
            // A dummy resource manager is enough because the marker uses Pathing's
            // default texture instead of an icon file from a pack.
            var dataReaderType = tmfAssembly.GetType("TmfLib.Content.IDataReader", true);
            var directoryReaderType = tmfAssembly.GetType("TmfLib.Content.DirectoryReader", true);
            var directoryReaderCtor = directoryReaderType.GetConstructor(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                new[] { typeof(string) },
                null);

            var dataReader = directoryReaderCtor.Invoke(new object[] { Path.GetTempPath() });

            var packResourceManagerType = tmfAssembly.GetType("TmfLib.PackResourceManager", true);
            var packResourceManagerCtor = packResourceManagerType.GetConstructor(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                new[] { dataReaderType },
                null);

            return packResourceManagerCtor.Invoke(new[] { dataReader });
        }

        private static object GetProperty(object instance, string propertyName)
        {
            return instance?.GetType()
                .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)
                ?.GetValue(instance);
        }
    }
}
