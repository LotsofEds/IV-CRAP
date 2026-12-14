using CCL.GTAIV;
using IVSDKDotNet;
using IVSDKDotNet.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static IVSDKDotNet.Native.Natives;

namespace MissionStuff.ivsdk.Helpers
{
    internal class BlipHelper
    {
        public static List<int> BlipHandles { get; private set; } = new List<int>();
        public static void GetBlipPool()
        {
            for (int i = 0; i < 129; i++)
            {
                int blip = -1;

                blip = GET_FIRST_BLIP_INFO_ID(i);
                if (DOES_BLIP_EXIST(blip) && !BlipHandles.Contains(blip))
                    BlipHandles.Add(blip);

                for (int b = 0; b < 15; b++)
                {
                    blip = GET_NEXT_BLIP_INFO_ID(i);
                    if (DOES_BLIP_EXIST(blip) && !BlipHandles.Contains(blip))
                        break;
                }

                if (DOES_BLIP_EXIST(blip) && !BlipHandles.Contains(blip))
                    BlipHandles.Add(blip);
            }
            for (int i = 0; i < BlipHandles.Count; i++)
            {
                if (!DOES_BLIP_EXIST(BlipHandles[i]))
                    BlipHandles.RemoveAt(i);
            }
        }
        public static void HideBlip(uint type, int exception)
        {
            foreach (int blipID in BlipHandles)
            {
                uint bType = GET_BLIP_INFO_ID_TYPE(blipID);
                if (bType != type)
                    continue;
                if (blipID == exception)
                    continue;

                uint bDisplay = GET_BLIP_INFO_ID_DISPLAY(blipID);
                if (GET_BLIP_SPRITE(blipID) >= 0 && GET_BLIP_SPRITE(blipID) <= 2)
                    CHANGE_BLIP_DISPLAY(blipID, (uint)eBlipDisplay.BLIP_DISPLAY_HIDDEN);
            }
        }
        public static void UnhideBlip(uint type, uint display)
        {
            foreach (int blipID in BlipHandles)
            {
                uint bType = GET_BLIP_INFO_ID_TYPE(blipID);
                if (bType != type)
                    continue;

                uint bDisplay = GET_BLIP_INFO_ID_DISPLAY(blipID);
                if (GET_BLIP_SPRITE(blipID) >= 0 && GET_BLIP_SPRITE(blipID) <= 2)
                    CHANGE_BLIP_DISPLAY(blipID, display);
            }
        }
    }
}
