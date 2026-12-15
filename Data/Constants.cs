using Microsoft.Maui.Devices;

namespace NituiAndreiLab7.Data;

public static class Constants
{
    public static readonly string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5064/"
            : "http://localhost:5064/";
}