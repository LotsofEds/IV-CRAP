using CCL;
using CCL.GTAIV;
using IVSDKDotNet;
using IVSDKDotNet.Enums;
using IVSDKDotNet.Native;
using MissionStuff.ivsdk.Helpers;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static IVSDKDotNet.Native.Natives;

namespace MissionStuff.ivsdk
{
    internal class NiksteinFiles
    {
        private static int missionSeq;

        private static int secBlip;
        public static void Init()
        {
            missionSeq = 0;
        }
        public static void UnInit()
        {
            missionSeq = 0;
            REMOVE_BLIP(secBlip);
        }
        public static void Tick()
        {
            if (NativeGame.IsScriptRunning("francis2b"))
            {
                if (missionSeq < 4)
                {
                    if (IS_THIS_PRINT_BEING_DISPLAYED("FM_COMMAND_14", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0))
                    {
                        if (missionSeq <= 0)
                            missionSeq = 1;
                    }
                    ProcessShowMessage();
                    ProcessRemoveRecords();
                    ProcessLeaveBuilding();
                }
            }
            else if (missionSeq > 0)
                UnInit();
        }
        private static void ProcessShowMessage()
        {
            if (missionSeq < 1)
                return;

            if (IS_THIS_PRINT_BEING_DISPLAYED("FM_COMMAND_16", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) ||
                IS_THIS_PRINT_BEING_DISPLAYED("FM_COMMAND_17", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) ||
                IS_THIS_PRINT_BEING_DISPLAYED("FM_COMMAND_18", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0))
            {
                if (missionSeq == 1)
                    missionSeq++;
                IVGame.ShowSubtitleMessage("~s~Go to the ~y~security room ~s~and remove all your records.");
            }
        }
        private static void ProcessLeaveBuilding()
        {
            if (missionSeq != 3)
                return;

            REMOVE_BLIP(secBlip);
            if (IS_SCREEN_FADED_OUT())
            {
                SET_CHAR_COORDINATES(Main.PlayerHandle, 93.8f, -683.321f, 8.598f);
                SET_CHAR_HEADING(Main.PlayerHandle, 90.0f);
                DO_SCREEN_FADE_IN(1000);
                SET_PLAYER_CONTROL(Main.PlayerIndex, true);
                IVGame.ShowSubtitleMessage("~s~Your tracks have been covered. Leave the building.");
                missionSeq++;
            }
        }
        private static void ProcessRemoveRecords()
        {
            if (missionSeq != 2)
                return;

            ProcessRecordBlip();
            ProcessGiveWanted();
            BlipHelper.HideBlip((uint)eBlipType.BLIP_TYPE_COORD, secBlip);

            if (LOCATE_CHAR_ANY_MEANS_3D(Main.PlayerHandle, 93.8f, -683.321f, 9.598f, 1.0f, 1.0f, 1.0f, true))
            {
                SET_PLAYER_CONTROL(Main.PlayerIndex, false);
                DO_SCREEN_FADE_OUT(1000);
                missionSeq++;
            }
        }
        private static void ProcessRecordBlip()
        {
            if (!DOES_BLIP_EXIST(secBlip))
            {
                ADD_BLIP_FOR_COORD(93.8f, -683.321f, 9.598f, out secBlip);

                NativeBlip pBlip = new NativeBlip(secBlip);

                pBlip.Icon = BlipIcon.Misc_Destination;
                pBlip.Name = "Security Room";
                pBlip.Display = eBlipDisplay.BLIP_DISPLAY_ARROW_AND_MAP;
            }
        }
        private static void ProcessGiveWanted()
        {
            if (!LOCATE_CHAR_ANY_MEANS_3D(Main.PlayerHandle, 93.8f, -683.321f, 9.598f, 150.0f, 150.0f, 150.0f, false))
            {
                ALTER_WANTED_LEVEL_NO_DROP(Main.PlayerIndex, 2);
                APPLY_WANTED_LEVEL_CHANGE_NOW(Main.PlayerIndex);
            }
        }
    }
}
