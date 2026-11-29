using System;
using GTA.Native;

namespace GTA
{
    /*
     * TODOS BEFORE PR:
     * - Add corresponding enums
     * - Test if MeasurementSystem delievers correct results
     * - Validate  YouTubeUploadStatus; Autosave;
     * 
     */
    public static class ProfileSettings
    {
        public static class Gamepad
        {
            public static PlayerTargetingMode TargetingMode
            {
                get => (PlayerTargetingMode)GetInt(ProfileSettingId.TargetingMode);
            }

            public static bool Vibration
            {
                get => GetBool(ProfileSettingId.ControllerVibration);
            }

            public static bool InvertLook
            {
                get => GetBool(ProfileSettingId.AxisInversion);
            }

            public static int FirstPersonControlType
            {
                get => GetInt(ProfileSettingId.ControllerControlConfigFps);
            }

            public static int ThirdPersonControlType
            {
                get => GetInt(ProfileSettingId.ControllerControlConfig);
            }

            public static int FirstPersonAimingSensitivity
            {
                get => GetInt(ProfileSettingId.FpsAimSensitivity);
            }

            public static int ThirdPersonAimingSensitivity
            {
                get => GetInt(ProfileSettingId.ControllerAimSensitivity);
            }

            public static int FirstPersonLookAroundSensitivity
            {
                get => GetInt(ProfileSettingId.FpsLookSensitivity);
            }

            public static int ThirdPersonLookAroundSensitivity
            {
                get => GetInt(ProfileSettingId.ControllerSensitivity);
            }

            public static int ThirdPersonAimLookDeadzone
            {
                get => GetInt(ProfileSettingId.AimDeadzone);
            }

            public static int FirstPersonAimLookDeadzone
            {
                get => GetInt(ProfileSettingId.FpsAimDeadzone);
            }

            public static int ThirdPersonAimLookAcceleration
            {
                get => GetInt(ProfileSettingId.AimAcceleration);
            }

            public static int FirstPersonAimLookAcceleration
            {
                get => GetInt(ProfileSettingId.FpsAimAcceleration);
            }

            public static bool AllowMovementWhenZoomed
            {
                get => GetBool(ProfileSettingId.ControllerSniperZoom);
            }

            public static bool SwitchHandbrakeWithDuckAndHydraulics
            {
                get => GetBool(ProfileSettingId.ControllerDuckHandbrake);
            }

            public static int DriveByControlType
            {
                get => GetInt(ProfileSettingId.ControllerDriveby);
            }
        }

        public static class KeyboardAndMouse
        {
            public static int MouseInputMethod
            {
                get => GetInt(ProfileSettingId.MouseType);
            }

            public static int MouseLookSensitivity
            {
                get => GetInt(ProfileSettingId.LookAroundSensitivity);
            }

            public static int MouseSmoothingScale
            {
                get => GetInt(ProfileSettingId.MouseWeightScale);
            }

            public static bool FineAimingControl
            {
                get => GetBool(ProfileSettingId.MouseAcceleration);
            }

            public static bool InvertMouseLook
            {
                get => GetBool(ProfileSettingId.MouseInversion);
            }

            public static bool ToggleAim
            {
                get => GetBool(ProfileSettingId.KbmToggleAim);
            }

            public static int FirstPersonAimType
            {
                get => GetInt(ProfileSettingId.FpsDefaultAimType);
            }

            public static int DefaultMouseDrivingControl
            {
                get => GetInt(ProfileSettingId.MouseDrive);
            }

            public static int DefaultMouseFlyingControl
            {
                get => GetInt(ProfileSettingId.MouseFly);
            }

            public static int DefaultMouseSubmarineControl
            {
                get => GetInt(ProfileSettingId.MouseSub);
            }

            public static int MouseDrivingSensitivity
            {
                get => GetInt(ProfileSettingId.MouseDrivingScale);
            }

            public static int MousePlaneSensitivity
            {
                get => GetInt(ProfileSettingId.MousePlaneScale);
            }
            public static int MouseHeliSensitivity
            {
                get => GetInt(ProfileSettingId.MouseHeliScale);
            }

            public static int MouseSubmarineSensitivity
            {
                get => GetInt(ProfileSettingId.MouseSubScale);
            }

            public static bool InvertMouseFlying
            {
                get => GetBool(ProfileSettingId.MouseInversionFlying);
            }

            public static bool InvertMouseSubmarine
            {
                get => GetBool(ProfileSettingId.MouseInversionSub);
            }

            public static int MouseFlyingControlType
            {
                get => GetInt(ProfileSettingId.MouseSwapRollYawFlying);
            }

            public static int AutoCenterMouseOnBikes
            {
                get => GetInt(ProfileSettingId.MouseAutocenterBike);
            }

            public static int AutoCenterMouseOnCars
            {
                get => GetInt(ProfileSettingId.MouseAutocenterCar);
            }

            public static int AutoCenterMouseOnAircraft
            {
                get => GetInt(ProfileSettingId.MouseAutocenterPlane);
            }

            public static bool KeyboardLightingEffects
            {
                get => GetBool(ProfileSettingId.ControllerLightEffect);
            }
        }

        public static class Audio
        {
            public static int SfxVolume
            {
                get => GetInt(ProfileSettingId.AudioSfxLevel);
            }

            public static int MusicVolume
            {
                get => GetInt(ProfileSettingId.AudioMusicLevel);
            }

            public static int DialogueBoost
            {
                get => GetInt(ProfileSettingId.AudioDialogueBoost);
            }

            public static bool AutoScanForMusic
            {
                get => GetBool(ProfileSettingId.AudioUrAutoscan);
            }

            public static int Output
            {
                get => GetInt(ProfileSettingId.AudioSpeakerOutput);
            }
        }

        public static class Camera
        {
            public static bool AllowIndependentCameraModes
            {
                get => GetBool(ProfileSettingId.FpsPersistentView);
            }

            public static int VehicleCameraHeight
            {
                get => GetInt(ProfileSettingId.DisplayCameraHeight);
            }

            public static int FirstPersonOnFootFieldOfView
            {
                get => GetInt(ProfileSettingId.FpsFieldOfView);
            }

            public static bool FirstPersonRagdoll
            {
                get => GetBool(ProfileSettingId.FpsRagdoll);
            }

            public static bool FirstPersonCombatRoll
            {
                get => GetBool(ProfileSettingId.FpsCombatroll);
            }

            public static bool FirstPersonHeadBobbing
            {
                get => GetBool(ProfileSettingId.FpsHeadbob);
            }

            public static bool FirstPersonThirdPersonCover
            {
                get => GetBool(ProfileSettingId.FpsThirdPersonCover);
            }

            public static bool FirstPersonVehicleAutoCenter
            {
                get => GetBool(ProfileSettingId.FpsVehAutoCenter);
            }

            public static bool FirstPersonVehicleHood
            {
                get => GetBool(ProfileSettingId.HoodCamera);
            }

            public static bool FirstPersonDriveByCameraRelativeToVehicle
            {
                get => GetBool(ProfileSettingId.FpsRelativeVehicleCameraDrivebyAiming);
            }
        }

        public static class Display
        {
            public static int Radar
            {
                get => GetInt(ProfileSettingId.DisplayRadarMode);
            }

            public static int Hud
            {
                get => GetInt(ProfileSettingId.DisplayHudMode);
            }

            public static int WeaponTarget
            {
                get => GetInt(ProfileSettingId.DisplayReticule);
            }

            public static int SimpleReticuleSize
            {
                get => GetInt(ProfileSettingId.DisplayReticuleSize);
            }

            public static bool GpsRoute
            {
                get => GetBool(ProfileSettingId.DisplayGps);
            }

            public static int Brightness
            {
                get => GetInt(ProfileSettingId.DisplayGamma);
            }

            public static int SafezoneSize
            {
                get => GetInt(ProfileSettingId.DisplaySafezoneSize);
            }

            public static bool ScreenKillEffects
            {
                get => GetBool(ProfileSettingId.DisplaySkfx);
            }

            public static bool Subtitles
            {
                get => GetBool(ProfileSettingId.DisplaySubtitles);
            }

            public static MeasurementSystem MeasurementSystem
            {
                get => (MeasurementSystem)GetInt(ProfileSettingId.MeasurementSystem);
            }
        }

        public static class Graphics
        {
            public static bool IgnoreSuggestedLimits
            {
                get => GetBool(ProfileSettingId.PcGfxVidOverride);
            }

            //public static int DirectXVersion

            
        }

        public static class AdvancedGraphics
        {
            
        }

        public static class VoiceChat
        {
            public static bool VoiceChatEnabled
            {
                get => GetBool(ProfileSettingId.PcVoiceEnabled);
            }

            public static class Listening
            {
                public static int OutputDevice
                {
                    get => GetInt(ProfileSettingId.PcVoiceOutputDevice);
                }

                public static int SfxVolumeDuringVoiceChat
                {
                    get => GetInt(ProfileSettingId.PcVoiceSoundVolume);
                }

                public static int MusicVolumeDuringVoiceChat
                {
                    get => GetInt(ProfileSettingId.PcVoiceMusicVolume);
                }
            }
            
            public static class Talking
            {
                public static bool MicrophoneEnabled
                {
                    get => GetBool(ProfileSettingId.PcVoiceTalkEnabled);
                }

                public static int VoiceVolume
                {
                    get => GetInt(ProfileSettingId.VoiceVolume);
                }

                public static int InputDevice
                {
                    get => GetInt(ProfileSettingId.PcVoiceInputDevice);
                }

                public static int VoiceChatMode
                {
                    get => GetInt(ProfileSettingId.PcVoiceChatMode);
                }

                public static int MicrophoneVolume
                {
                    get => GetInt(ProfileSettingId.PcVoiceMicVolume);
                }

                public static int MicrophoneSensitivity
                {
                    get => GetInt(ProfileSettingId.PcVoiceMicSensitivity);
                }
            }
        }

        public static class Notifications
        {
            private static readonly int[] s_messageDelays =
            {
                0,
                60 * 1000,
                2 * 60 * 1000,
                3 * 60 * 1000,
                4 * 60 * 1000,
                5 * 60 * 1000,
                10 * 60 * 1000,
                15 * 60 * 1000,
                30 * 60 * 1000,
                60 * 60 * 1000,
            };

            public static bool PhoneAlerts
            {
                get => GetBool(ProfileSettingId.FeedPhone);
            }

            public static bool StatsAlerts
            {
                get => GetBool(ProfileSettingId.FeedStats);
            }

            public static bool CrewUpdates
            {
                get => GetBool(ProfileSettingId.FeedCrew);
            }

            public static bool FriendUpdates
            {
                get => GetBool(ProfileSettingId.FeedFriends);
            }

            public static bool RockstarGamesServices
            {
                get => GetBool(ProfileSettingId.FeedSocial);
            }

            public static bool Store
            {
                get => GetBool(ProfileSettingId.FeedStore);
            }

            public static bool Tooltips
            {
                get => GetBool(ProfileSettingId.FeedTooptip);
            }

            public static int MessageFrequency
            {
                get
                {
                    int level = GetInt(ProfileSettingId.FeedDelay);

                    if (level < 0 || level >= s_messageDelays.Length)
                    {
                        return 0;
                    }

                    return s_messageDelays[level];
                }
            }
        }

        public static class RockstarEditor
        {
            private static readonly int[] s_storageLimits =
            {
                250, 
                500,
                750,
                1 * 1024,       // 1 GiB
                (3 * 1024) / 2, // 1.5 GiB
                2 * 1024,       // 2 GiB
                5 * 1024,       // ...
                10 * 1024,
                15 * 1024,
                25 * 1024,
                50 * 1024,
            };

            /// <summary>
            /// Gets the amount of <c>MiB(Mebibyte, not MB)</c> of storage the rockstar editor is allowed to use.
            /// </summary>
            public static int AllocatedStorage
            {
                get
                {
                    int level = GetInt(ProfileSettingId.ReplayMemLimit);

                    if (level < 0 || level >= s_storageLimits.Length)
                    {
                        return 0;
                    }

                    return s_storageLimits[level];
                }
            }

            public static bool AutoSaveActionReplayOnDeath
            {
                get => GetBool(ProfileSettingId.ReplayAutoSaveRecording);
            }

            public static VideoUploadPrivacy YouTubeUploadStatus
            {
                get => (VideoUploadPrivacy)GetInt(ProfileSettingId.VideoUploadPrivacy);
            }

            public static bool RockstarEditorTooltips
            {
                get => GetBool(ProfileSettingId.RockstarEditorTooltip);
            }

            public static bool UpgradeGraphicsSettingsForVideoExport
            {
                get => GetBool(ProfileSettingId.VideoExportGraphicsUpgrade);
            }
        }

        public static class SavingAndStartup
        {
            public static bool LandingPage
            {
                get => GetBool(ProfileSettingId.LandingPage);
            }

            public static int StartupFlow
            {
                get => GetInt(ProfileSettingId.StartUpFlow);
            }

            public static bool Autosave
            {
                get => GetBool(ProfileSettingId.DisplayAutosaveMode);
            }
        }

        private static int GetInt(ProfileSettingId profileSetting)
        {
            return Function.Call<int>(Hash.GET_PROFILE_SETTING, profileSetting);
        }

        private static bool GetBool(ProfileSettingId profileSetting)
        {
            return GetInt(profileSetting) == 1;
        }

        public static bool AreValid => Function.Call<bool>(Hash.ARE_PROFILE_SETTINGS_VALID);
    }
}
