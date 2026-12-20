using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DWAP
{
    public class Addresses
    {
        public static ulong ByteOffset = 0x00000001;
        public static ulong ShortOffset = 0x00000002;
        public static ulong IntOffset = 0x00000004;
        public static ulong TechniqueOffset = 12 * ByteOffset + 2 * ShortOffset;

        public static ulong LastScript = 0x00134FDC;
        public static ulong MaxHp = 0x001557F0;
        public static ulong MaxMp = 0x001557F2;
        public static ulong CurrentOffense = 0x001557E0;
        public static ulong CurrentDefence = 0x001557E2;
        public static ulong CurrentSpeed = 0x001557E4;
        public static ulong CurrentBrains = 0x001557E6;
        public static ulong InventorySize = 0x000DD4CE;
        public static ulong ItemBankBaseAddress = 0x001BDF2C;
        public static ulong CurrentBits = 0x00134EB8;

        public static ulong Starter1 = 0x000EE9D8;
        public static ulong Starter2 = 0x000EE9D0;

        public static ulong TechniqueSlot1 = 0x001557EC;

        public static ulong TechniqueStartAddress = 0x0012623C;
        public static ulong LearningChanceStartAddress = 0x00125FA4;

        public static ulong MonochromeProfitAddress = 0x0013500C;
        public static ulong HasBeatenDrimogemon = 0x001BE130;
        public static ulong MeramonTunnel_State = 0x001BE043;
        public static ulong MeramonTunnel_DrimogemonState = 0x001BE042;
        public static ulong MeramonTunnel_DiggingState = 0x001BE04F;
        // Nanimon's recruit quest progress counter - reaches 5 once all five
        // spots have been visited.
        public static ulong NanimonQuestProgress = 0x001BE046;

        public static ulong CardStartAddress = 0x001bdfac;

        public static ulong ChartStartAddress = 0x001be00d;
        public static ulong ProsperityPoints = 0x001BE032;
        public static ulong MtInfinityUnlocked = 0x001BDFF9; // Cards & Triggers ID 354, bit 2
        public static ulong InventoryAddonOneUnlocked = 0x001BDFD2; // Cards & Triggers ID 47, bit 7
        public static ulong InventoryAddonTwoUnlocked = 0x001BDFD3; // Cards & Triggers ID 48, bit 0

        // Jump table entry for the chest routine's "inventory full" state, and
        // the code addresses it can point at. See UpdateChests().
        public static ulong ChestInventoryFullState = 0x001143A8;
        public static int ChestCloseLidCode = unchecked((int)0x800AA960);
        public static int ChestFinishCode = unchecked((int)0x800AA984);
        // Same entry as written by an earlier version of this client
        public static int ChestMarkTakenCode = unchecked((int)0x800AA928);

        // What the player is currently doing; 14 = interacting with a chest
        public static ulong PlayerActionMode = 0x00134C91;
        public const byte PlayerActionChest = 14;

        // Chests in the current map: 8 slots of 56 bytes
        public static ulong ChestSlots = 0x00150F00;
        public const int ChestSlotCount = 8;
        public const int ChestSlotSize = 56;
        public const int ChestLidAngle = 24;   // int, 0 = closed, -160 = open
        public const int ChestTrigger = 48;    // ushort, "item taken" trigger ID
        public const int ChestItem = 50;       // byte, 0xFF = slot unused
        public const int ChestIsOpened = 51;   // byte, 1 = "already empty" when used
        public const int ChestLidHalfOpenAngle = -80;
        public static ulong TriggerStartAddress = 0x001BDFCD;

        public static ulong RecruitmentFunctionAddress = 0x00000000;
    }
}
