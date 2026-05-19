using BaseLib.Abstracts;
using BaseLib.Extensions;
using PharloomsAscent.PharloomsAscentCode.Extensions;
using Godot;

namespace PharloomsAscent.PharloomsAscentCode.Powers;

public abstract class PharloomsAscentPower : CustomPowerModel
{
    //Loads from PharloomsAscent/images/powers/your_power.png
    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }
}