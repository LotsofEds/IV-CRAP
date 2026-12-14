using CCL.GTAIV;
using IVSDKDotNet;
using IVSDKDotNet.Enums;
using MissionStuff.ivsdk.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static IVSDKDotNet.Native.Natives;

namespace MissionStuff.ivsdk.MissionChanges
{
    internal class ItsLikeSpeed
    {
        // IniShit
        private static uint armTime;
        private static float coolRate;
        private static float initSpdLimit;
        private static float threshSpdLimit;
        private static float finalSpdLimit;
        private static uint defuseTime;
        private static uint pauseTime;

        // PedShit
        //private static int[] myPeds;
        //private static int[] myCars;

        // TimerShit
        private static float spdTimer;
        private static uint aTimer;
        private static uint dTimer;
        private static uint delayTimer;
        private static uint bpTimer;

        // BooleShit
        private static bool missionStart;
        private static bool loseWanted;
        private static bool increaseSpeed;

        // OtherShit
        private static int missionSeq;
        private static int missionVeh;
        private static int packiePed;
        private static int soundID;
        private static uint carHealth;
        private static float boomMeter;
        private static uint beepTime;
        public static void Init(SettingsFile settings)
        {
            armTime = settings.GetUInteger("IT'S UNFINISHED, IT'S LIKE SPEED!", "ExplodeTime", 10000);
            coolRate = settings.GetFloat("IT'S UNFINISHED, IT'S LIKE SPEED!", "CooldownRate", 500);
            initSpdLimit = settings.GetFloat("IT'S UNFINISHED, IT'S LIKE SPEED!", "InitialSpeedLimit", 11.111f);
            threshSpdLimit = settings.GetFloat("IT'S UNFINISHED, IT'S LIKE SPEED!", "ThreshSpeedLimit", 16.666f);
            finalSpdLimit = settings.GetFloat("IT'S UNFINISHED, IT'S LIKE SPEED!", "FinalSpeedLimit", 25.0f);
            defuseTime = settings.GetUInteger("IT'S UNFINISHED, IT'S LIKE SPEED!", "DefuseTime", 90000);
            pauseTime = settings.GetUInteger("IT'S UNFINISHED, IT'S LIKE SPEED!", "PauseTime", 3000);

            //myPeds = new int[4];
            //myCars = new int[4];
        }
        public static void UnInit()
        {
            spdTimer = 0;
            aTimer = 0;
            dTimer = 0;
            delayTimer = 0;
            bpTimer = 0;
            missionSeq = 0;
            boomMeter = 0;
            RELEASE_SOUND_ID(soundID);
            increaseSpeed = false;
            loseWanted = false;
            missionStart = false;
        }
        public static void Tick()
        {
            if (NativeGame.IsScriptRunning("packie1"))
            {
                if (!missionStart && IS_THIS_PRINT_BEING_DISPLAYED("CONT_LOCK", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0))
                    missionStart = true;

                else if (missionStart)
                {
                    GetMissionVehicleAndPed();
                    ProcessHandleShitPeds();
                    ProcessSpeedLimit();
                    ProcessUI();
                    if (LOCATE_CHAR_ANY_MEANS_3D(Main.PlayerHandle, -513.5f, 332.0f, 7.0f, 100, 100, 40, false) || IS_THIS_HELP_MESSAGE_BEING_DISPLAYED("GRENHLP2"))
                    {
                        if (missionSeq <= 1)
                            missionSeq = 2;
                    }
                    ProcessGarageDoor();
                    ShowBombMessage();
                    ProcessLoseWanted();
                }
            }
            else if (missionStart)
                UnInit();
        }
        private static void GetMissionVehicleAndPed()
        {
            if (missionSeq <= 0)
            {
                GET_CAR_CHAR_IS_USING(Main.PlayerHandle, out int pVeh);
                if (!DOES_VEHICLE_EXIST(pVeh))
                    return;

                foreach (var ped in PedHelper.PedHandles)
                {
                    int pedHandle = ped.Value;
                    if (!DOES_CHAR_EXIST(pedHandle))
                        continue;
                    if (!IS_PED_A_MISSION_PED(pedHandle))
                        continue;
                    if (pedHandle == Main.PlayerHandle)
                        continue;

                    GET_CHAR_MODEL(pedHandle, out int pModel);
                    if (pModel == GET_HASH_KEY_2("ig_packie_mc"))
                        packiePed = pedHandle;
                }

                GET_CAR_MODEL(pVeh, out uint vModel);
                if (IS_CAR_A_MISSION_CAR(pVeh) && vModel == GET_HASH_KEY_2("yankee"))
                {
                    soundID = GET_SOUND_ID();
                    missionVeh = pVeh;
                    missionSeq = 1;
                }
            }
        }
        private static void ProcessHandleShitPeds()
        {
            if (!DOES_VEHICLE_EXIST(missionVeh))
                return;

            GET_CAR_SPEED(missionVeh, out float pSpd);
            foreach (var ped in PedHelper.PedHandles)
            {
                int pedHandle = ped.Value;
                if (!DOES_CHAR_EXIST(pedHandle))
                    continue;
                if (!IS_PED_A_MISSION_PED(pedHandle))
                    continue;
                if (pedHandle == Main.PlayerHandle)
                    continue;
                if (pedHandle == packiePed)
                    continue;

                if (IS_CHAR_IN_ANY_CAR(pedHandle) && !IS_CHAR_ON_SCREEN(pedHandle))
                {
                    GET_CAR_CHAR_IS_USING(pedHandle, out int pedCar);
                    GET_CAR_SPEED(pedCar, out float pedSpd);
                    GET_DRIVER_OF_CAR(pedCar, out int driverPed);

                    if (pedSpd > pSpd && pedHandle == driverPed)
                    {
                        if (IS_CHAR_FACING_CHAR(Main.PlayerHandle, pedHandle, 30) && IS_CHAR_FACING_CHAR(pedHandle, Main.PlayerHandle, 30) && pSpd > 5)
                            SET_CAR_FORWARD_SPEED(pedCar, 2);
                        else if (pedSpd > pSpd + 5)
                            SET_CAR_FORWARD_SPEED(pedCar, pSpd + 5);
                    }
                }
            }
        }
        private static void ShowBombMessage()
        {
            IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_30", "~s~Turns out those grenades were extra payload for a bomb! Keep your speed up while Packie defuses it.");

            if (missionSeq != 2)
                return;

            CANCEL_CURRENTLY_PLAYING_AMBIENT_SPEECH(packiePed);

            if (IS_THIS_HELP_MESSAGE_BEING_DISPLAYED("GRENHLP2"))
                return;

            CLEAR_HELP();
            SAY_AMBIENT_SPEECH(packiePed, "Surprised", true, true, 0);

            PRINT_NOW("TM_2_30", 6000, true);
            GET_GAME_TIMER(out dTimer);
            GET_GAME_TIMER(out aTimer);
            missionSeq++;
        }
        private static void ProcessSpeedLimit()
        {
            if (missionSeq < 3 || missionSeq > 5)
                return;

            SET_CAR_DENSITY_MULTIPLIER(1.0f);
            GET_CAR_SPEED(missionVeh, out float speed);

            if (speed <= threshSpdLimit)
            {
                float incrRate = ((threshSpdLimit - speed) / (threshSpdLimit - initSpdLimit)) * 1000;

                incrRate = GenHelp.Clamp(incrRate, 0, 1000);
                boomMeter += Main.frameTime * 1000;
            }

            else
            {
                float decrRate = ((speed - threshSpdLimit) / (finalSpdLimit - threshSpdLimit)) * coolRate;

                decrRate = GenHelp.Clamp(decrRate, 0, coolRate);
                boomMeter -= Main.frameTime * decrRate;
                if (boomMeter < 0)
                    boomMeter = 0;
            }
            if (boomMeter >= armTime / 2)
                SAY_AMBIENT_SPEECH(packiePed, "Explosion_is_imminent", false, true, 0);

            if (boomMeter >= armTime)
                EXPLODE_CAR(missionVeh, true, false);

            ProcessDefuseAnim();
            ProcessBeeps();
            ProcessDamage();
            ProcessHelpAndWanted();

            if (Main.gTimer >= dTimer + defuseTime)
            {
                CANCEL_CURRENTLY_PLAYING_AMBIENT_SPEECH(packiePed);
                SAY_AMBIENT_SPEECH(packiePed, "Thanks", true, false, 0);
                missionSeq++;
                RELEASE_SOUND_ID(soundID);
            }
        }
        private static void ProcessDefuseAnim()
        {
            if (!IS_CHAR_PLAYING_ANIM(packiePed, "veh@truck", "hotwire"))
                _TASK_PLAY_ANIM_SECONDARY_NO_INTERRUPT(packiePed, "hotwire", "veh@truck", 4.0f, 0, 0, 1, 0, -1);
            else
            {
                GET_CHAR_ANIM_CURRENT_TIME(packiePed, "veh@truck", "hotwire", out float animTime);
                if (animTime > 0.45)
                    SET_CHAR_ANIM_CURRENT_TIME(packiePed, "veh@truck", "hotwire", 0.17f);
            }
        }
        private static void ProcessBeeps()
        {
            beepTime = (uint)(10000 / (10 + ((float)boomMeter / armTime) * 40));

            if (Main.gTimer >= bpTimer + beepTime)
            {
                PLAY_SOUND_FROM_VEHICLE(soundID, "F5_TRUCK_ARSON_BOMB_BLEEP", missionVeh);
                GET_GAME_TIMER(out bpTimer);
            }
        }
        private static void ProcessHelpAndWanted()
        {
            if (missionSeq < 4)
                IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_29", "~s~If you drive slowly the detonation bar will increase. If the bar is full, the bomb explodes.");
            else if (missionSeq < 5)
                IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_26", "~s~Packie will take longer to defuse the bomb if you crash the truck so be careful with your driving.");

            if (Main.gTimer >= aTimer + 6000)
            {
                if (missionSeq < 4)
                {
                    PRINT_HELP("TM_2_29");
                    missionSeq++;
                }
                if (Main.gTimer >= aTimer + 12000 && missionSeq < 5)
                {
                    PRINT_HELP("TM_2_26");
                    missionSeq++;
                }
                if (PLAYER_HAS_GREYED_OUT_STARS(Main.PlayerIndex) || !IS_WANTED_LEVEL_GREATER(Main.PlayerIndex, 2))
                {
                    ALTER_WANTED_LEVEL_NO_DROP(Main.PlayerIndex, 3);
                    APPLY_WANTED_LEVEL_CHANGE_NOW(Main.PlayerIndex);
                }
            }
        }
        private static void ProcessLoseWanted()
        {
            if (missionSeq != 6)
                return;

            if (!loseWanted && IS_WANTED_LEVEL_GREATER(Main.PlayerIndex, 0))
            {
                IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_27", "~s~Lose your wanted level.");
                PRINT_NOW("TM_2_27", 6000, true);
                loseWanted = true;
            }
            else if (loseWanted && !IS_WANTED_LEVEL_GREATER(Main.PlayerIndex, 0))
            {
                PRINT_NOW("CONT_LOCK", 6000, true);
                loseWanted = false;
            }
        }
        private static void ProcessDamage()
        {
            GET_CAR_HEALTH(missionVeh, out uint vHealth);
            if (vHealth < carHealth && Main.gTimer > delayTimer + pauseTime)
            {
                bool weaponDmg = false;
                if (HAS_CAR_BEEN_DAMAGED_BY_WEAPON(missionVeh, 46) || HAS_CAR_BEEN_DAMAGED_BY_WEAPON(missionVeh, 49)
                    || HAS_CAR_BEEN_DAMAGED_BY_WEAPON(missionVeh, 50) || HAS_CAR_BEEN_DAMAGED_BY_WEAPON(missionVeh, 54))
                    weaponDmg = false;
                else if (HAS_CAR_BEEN_DAMAGED_BY_WEAPON(missionVeh, 57))
                    weaponDmg = true;

                if (!weaponDmg)
                {
                    GET_GAME_TIMER(out delayTimer);
                    dTimer += pauseTime;
                }
            }
            GET_CAR_HEALTH(missionVeh, out carHealth);

            CLEAR_CAR_LAST_WEAPON_DAMAGE(missionVeh);
        }
        private static void ProcessUI()
        {
            if (missionSeq < 3 || missionSeq > 5)
                return;

            float meterSize = boomMeter / (armTime * 10.0f);
            float meterPos = 0.9f - (0.1f - meterSize) / 2;

            int r = 0, g = 0, b = 0;

            DRAW_RECT(0.9f, 0.75f, 0.105f, 0.015f, 0, 0, 0, 120);
            DRAW_RECT(0.9f, 0.75f, 0.1f, 0.01f, 100, 100, 100, 200);
            if ((float)boomMeter / armTime >= 0.5)
            {
                r = (int)(((255 - 153) * 2) * (((float)boomMeter / armTime) - 0.5));
                g = (int)(((255 - 69) * 2) * (((float)boomMeter / armTime) - 0.5));
                b = (int)(((255 - 69) * 2) * (((float)boomMeter / armTime) - 0.5));
            }
            DRAW_RECT(meterPos, 0.75f, meterSize, 0.01f, 255 - r, 255 - g, 255 - b, 255);

            SET_TEXT_FONT(0);
            SET_TEXT_SCALE(0.15f, 0.3f);
            SET_TEXT_COLOUR(255, 255, 255, 255);
            SET_TEXT_EDGE(true, 10, 10, 10, 255);
            SET_TEXT_CENTRE(true);

            IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_27", "Detonation:");
            //IVText.TheIVText.ReplaceTextOfTextLabel("TM_2_27", spdTimer.ToString());
            DISPLAY_TEXT(0.9f, 0.72f, "TM_2_27");
        }
        private static void ProcessGarageDoor()
        {
            if (IS_WANTED_LEVEL_GREATER(Main.PlayerIndex, 0) || (missionSeq >= 2 && missionSeq < 6))
            {
                CLOSE_GARAGE("PaulMH3");
                if (missionSeq >= 3)
                    BlipHelper.HideBlip((uint)eBlipType.BLIP_TYPE_COORD, -1);
            }
            else if (missionSeq >= 6)
                BlipHelper.UnhideBlip((uint)eBlipType.BLIP_TYPE_COORD, (uint)eBlipDisplay.BLIP_DISPLAY_ARROW_AND_MAP);
        }
    }
}
