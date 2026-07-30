using System;
using HLab.Sys.Monitors;
using System.Diagnostics;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace HLab.Sys.Windows.Monitors;

public class MonitorDeviceConnection : DisplayDevice
{
   [XmlIgnore]
   public new PhysicalAdapter Parent
   {
      get
      {
         if (base.Parent is PhysicalAdapter adapter) return adapter;
         throw new InvalidOperationException("Parent is not a PhysicalAdapter");
      }
      set => base.Parent = value;
   }

   public MonitorDevice Monitor { get; set; }

   class EdidDesign : Edid
   {
      public EdidDesign()
      {
         //if (!Design.IsDesignMode) throw new InvalidOperationException("Only for design mode");
         HKeyName = "HKLM://";
         ManufacturerCode = "SAM";
         ProductCode = "S24D300";
         Serial= "123456789";
         Week = 42;
         Year = 2024;   
         Version = "1.0";
         Digital = true;
         BitDepth = 8;
         VideoInterface = "Dvi";
         PhysicalWidth = 600;
         PhysicalHeight = 340;
         Model = "S24D300";
         SerialNumber = "S/N: 123456789";
         Gamma = 2.2;
         DpmsStandbySupported = true;
         DpmsSuspendSupported = true;
         DpmsActiveOffSupported = true;
         YCrCb444Support = true;
         YCrCb422Support = true;
         sRGB = 0.98;
         RedX = 0.64;
         RedY = 0.33;
         GreenX = 0.3;
         GreenY = 0.6;
         BlueX = 0.15;
         BlueY = 0.06;
         WhiteX = 0.3127;
         WhiteY = 0.3127;
         Checksum = int.MinValue;
      }

   }

   public static MonitorDeviceConnection MonitorDesign
   {
      get
      {
         //if (!Design.IsDesignMode) throw new InvalidOperationException("Only for design mode");

         return new MonitorDeviceConnection
         {
            Monitor = new MonitorDevice
            {
               Edid = new EdidDesign()
            },
         };
      }
   }

   //------------------------------------------------------------------------
   public override bool Equals(object obj) => obj is MonitorDeviceConnection other ? Id == other.Id : base.Equals(obj);


   public override int GetHashCode()
   {
      return ("DisplayMonitor" + Id).GetHashCode();
   }

   void OpenRegKey(string keyString)
   {

      keyString = keyString.Replace(@"\MACHINE\", @"\HKEY_LOCAL_MACHINE\");
      keyString = keyString.Replace(@"\USER\", @"\HKEY_CURRENT_USER\");

      using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Applets\Regedit", true))
      {

         if (key == null) return;
         var value = key.GetValue("LastKey").ToString();

         var list = value.Split('\\');
         if (list.Length > 0)
         {
            keyString = keyString.Replace(@"\REGISTRY\", @$"{list[0]}\");
            key.SetValue("LastKey", keyString);
         }
      }

      Process.Start("regedit.exe");
   }


   public void DisplayValues(Action<string, string, Action?, bool> addValue)
   {
      //addValue("Registry", Edid.HKeyName, () => { OpenRegKey(Edid.HKeyName); }, false);
      //addValue("Microsoft Id", PhysicalId, null, false);

      if (Parent != null)
      {
         // EnumDisplaySettings
         addValue("", "EnumDisplaySettings", null, true);
         addValue("显示方向", Parent.CurrentMode?.DisplayOrientation.ToString() ?? "", null, false);
         addValue("位置", Parent.CurrentMode?.Position.ToString() ?? "", null, false);
         addValue("像素分辨率", Parent.CurrentMode?.Pels.ToString() ?? "", null, false);
         addValue("色深", Parent.CurrentMode?.BitsPerPixel.ToString() ?? "", null, false);
         addValue("刷新率", Parent.CurrentMode?.DisplayFrequency.ToString() ?? "", null, false);
         addValue("显示标志", Parent.CurrentMode?.DisplayFlags.ToString() ?? "", null, false);
         addValue("固定输出", Parent.CurrentMode?.DisplayFixedOutput.ToString() ?? "", null, false);

         // GetDeviceCaps
         addValue("", "GetDeviceCaps", null, true);
         addValue("尺寸", Parent.Capabilities.Size.ToString(), null, false);
         addValue("分辨率", Parent.Capabilities.Resolution.ToString(), null, false);
         addValue("逻辑像素", Parent.Capabilities.LogPixels.ToString(), null, false);
         addValue("色深(bits)", Parent.Capabilities.BitsPixel.ToString(), null, false);
         //AddValue("Color Planes", Monitor.Adapter.DeviceCaps.Planes.ToString());
         addValue("宽高比", Parent.Capabilities.Aspect.ToString(), null, false);
         //AddValue("BltAlignment", Monitor.Adapter.DeviceCaps.BltAlignment.ToString());

         //GetDpiForMonitor
         addValue("", "GetDpiForMonitor", null, true);
         addValue("有效 DPI", Parent.EffectiveDpi.ToString(), null, false);
         addValue("角分辨率 DPI", Parent.AngularDpi.ToString(), null, false);
         addValue("原始 DPI", Parent.RawDpi.ToString(), null, false);

         // GetMonitorInfo
         addValue("", "GetMonitorInfo", null, true);
         addValue("主显示器", Parent.Primary.ToString(), null, false);
         addValue("显示器区域", Parent.MonitorArea.ToString(), null, false);
         addValue("工作区域", Parent.WorkArea.ToString(), null, false);


         //// EDID
         addValue("", "EDID", null, true);
         addValue("制造商代码", Monitor?.Edid?.ManufacturerCode, null, false);
         addValue("产品代码", Monitor?.Edid?.ProductCode, null, false);
         addValue("序列号", Monitor?.Edid?.Serial, null, false);
         addValue("型号", Monitor?.Edid?.Model, null, false);
         addValue("完整序列号", Monitor?.Edid?.SerialNumber, null, false);
         addValue("尺寸(mm) 宽", Monitor?.Edid?.PhysicalWidth.ToString(), null, false);
         addValue("尺寸(mm) 高", Monitor?.Edid?.PhysicalHeight.ToString(), null, false);
         addValue("视频接口", Monitor?.Edid?.VideoInterface.ToString(), null, false);

         // GetScaleFactorForMonitor
         addValue("", "GetScaleFactorForMonitor", null, true);
         addValue("缩放系数", Parent.ScaleFactor.ToString(CultureInfo.CurrentCulture) ?? "", null, false);

         // EnumDisplayDevices
         addValue("", "EnumDisplayDevices", null, true);
         addValue("设备 ID", Parent.Id, null, false);
         addValue("设备注册表键", Parent.DeviceKey, null, false);
         addValue("设备描述", Parent.DeviceString, null, false);
         addValue("设备名", Parent.DeviceName, null, false);
         addValue("状态标志", Parent.State.ToString(), null, false);
      }

      addValue("", "EnumDisplayDevices", null, true);
      addValue("设备 ID", Id, null, false);
      addValue("设备注册表键", DeviceKey, null, false);
      addValue("设备描述", DeviceString, null, false);
      addValue("设备名", DeviceName, null, false);
      addValue("状态标志", State.ToString(), null, false);

   }
   public override string ToString() => DeviceString;

}