namespace BreakoutProj;

// This entire class exists to find out if the user is using a
// PC or Mobile device
public class DeviceTypeFinder : IDeviceInfo
{
    public string Model { get; }
    public string Manufacturer { get; }
    public string Name { get; }
    public string VersionString { get; }
    public Version Version { get; }
    public DevicePlatform Platform { get; }
    public DeviceIdiom Idiom { get; }
    public DeviceType DeviceType { get; }

    public static int FindDeviceFormat()
    {
        if (DeviceInfo.Current.Idiom == DeviceIdiom.Desktop)
            return 0;
        
        if (DeviceInfo.Current.Idiom == DeviceIdiom.Phone || DeviceInfo.Current.Idiom == DeviceIdiom.Tablet)
            return 1;
        
        return 2;
    }
}