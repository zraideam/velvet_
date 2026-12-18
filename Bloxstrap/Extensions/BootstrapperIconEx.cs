using System.Drawing;
using System.Reflection;
using System.IO;

namespace Bloxstrap.Extensions
{
    static class BootstrapperIconEx
    {
        public static IReadOnlyCollection<BootstrapperIcon> Selections => new BootstrapperIcon[]
        {
            BootstrapperIcon.IconVelvet,
            BootstrapperIcon.IconBloxstrap,
            BootstrapperIcon.Icon2022,
            BootstrapperIcon.Icon2019,
            BootstrapperIcon.Icon2017,
            BootstrapperIcon.IconLate2015,
            BootstrapperIcon.IconEarly2015,
            BootstrapperIcon.Icon2011,
            BootstrapperIcon.Icon2008,
            BootstrapperIcon.IconBloxstrapClassic,
            BootstrapperIcon.IconCustom
        };

        // small note on handling icon sizes
        // i'm using multisize icon packs here with sizes 16, 24, 32, 48, 64 and 128
        // use this for generating multisize packs: https://www.aconvert.com/icon/

        private static Icon? LoadIconFromEmbeddedResource(string resourceName)
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                // Embedded resources in this project are prefixed with the root namespace "Bloxstrap"
                string fullName = $"Bloxstrap.Resources.{resourceName}.ico";
                using var stream = assembly.GetManifestResourceStream(fullName);
                if (stream != null)
                {
                    // In single-file publish, Icon constructor from manifest stream can throw NotImplementedException
                    // Read into MemoryStream first
                    using var ms = new MemoryStream();
                    stream.CopyTo(ms);
                    ms.Position = 0;
                    return new Icon(ms);
                }
                App.Logger.WriteLine("BootstrapperIconEx::LoadIconFromEmbeddedResource", $"Resource not found: {fullName}");
            }
            catch (Exception ex)
            {
                App.Logger.WriteLine("BootstrapperIconEx::LoadIconFromEmbeddedResource", $"Failed to load {resourceName}: {ex.Message}");
            }
            return null;
        }

        public static Icon GetIcon(this BootstrapperIcon icon)
        {
            const string LOG_IDENT = "BootstrapperIconEx::GetIcon";

            // load the custom icon file
            if (icon == BootstrapperIcon.IconCustom)
            {
                Icon? customIcon = null;
                string location = App.Settings.Prop.BootstrapperIconCustomLocation;

                if (String.IsNullOrEmpty(location))
                {
                    App.Logger.WriteLine(LOG_IDENT, "Warning: custom icon is not set.");
                }
                else
                {
                    try
                    {
                        customIcon = new Icon(location);
                    }
                    catch (Exception ex)
                    {
                        App.Logger.WriteLine(LOG_IDENT, $"Failed to load custom icon!");
                        App.Logger.WriteException(LOG_IDENT, ex);
                    }
                }

                return customIcon ?? LoadIconFromEmbeddedResource("IconBloxstrap") ?? SystemIcons.Application;
            }

            return icon switch
            {
                BootstrapperIcon.IconVelvet => LoadIconFromEmbeddedResource("IconVelvet") ?? SystemIcons.Application,
                BootstrapperIcon.IconBloxstrap => LoadIconFromEmbeddedResource("IconBloxstrap") ?? SystemIcons.Application,
                BootstrapperIcon.Icon2008 => LoadIconFromEmbeddedResource("Icon2008") ?? SystemIcons.Application,
                BootstrapperIcon.Icon2011 => LoadIconFromEmbeddedResource("Icon2011") ?? SystemIcons.Application,
                BootstrapperIcon.IconEarly2015 => LoadIconFromEmbeddedResource("IconEarly2015") ?? SystemIcons.Application,
                BootstrapperIcon.IconLate2015 => LoadIconFromEmbeddedResource("IconLate2015") ?? SystemIcons.Application,
                BootstrapperIcon.Icon2017 => LoadIconFromEmbeddedResource("Icon2017") ?? SystemIcons.Application,
                BootstrapperIcon.Icon2019 => LoadIconFromEmbeddedResource("Icon2019") ?? SystemIcons.Application,
                BootstrapperIcon.Icon2022 => LoadIconFromEmbeddedResource("Icon2022") ?? SystemIcons.Application,
                BootstrapperIcon.IconBloxstrapClassic => LoadIconFromEmbeddedResource("IconBloxstrapClassic") ?? SystemIcons.Application,
                _ => LoadIconFromEmbeddedResource("IconBloxstrap") ?? SystemIcons.Application
            };
        }
    }
}
