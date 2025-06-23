using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Windows.Media;

namespace StudentInfoSystem.UI.Services;

public static class RenderService
{
    public static void SetRenderMode(bool useHardwareRendering)
    {
        RenderOptions.ProcessRenderMode = useHardwareRendering ?
            RenderMode.Default :
            RenderMode.SoftwareOnly;
    }

    public static void ForceGPUAcceleration()
    {
        //if (RenderCapability.Tier >= RenderTier.Tier2)
        //{
        //    RenderOptions.ProcessRenderMode = RenderMode.Default;
        //}
    }
}
