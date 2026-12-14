using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using CTDynamicModMenu.Commands;
using FSAutoQuest.Events;
using FSAutoQuest.Vats;
using UnityEngine;

namespace FSAutoQuest.Menu
{
    [BepInPlugin("com.halil.fsautoquest.menu", "FSAutoQuest - Turkce Mod Menu & Dugmeler", "0.6.0")]
    [BepInDependency("com.halil.fsautoquest")]
    [BepInDependency("Toemmsen96.CTDynamicModMenu", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("toemmsen.FSCheats", BepInDependency.DependencyFlags.SoftDependency)]
    public class MenuPlugin : BaseUnityPlugin
    {
        private AutoQuestToggleCommand _toggle;
        private AutoReturnToggleCommand _autoReturn;
        private InstantReturnToggleCommand _instantReturn;
        private InstantQuestTravelToggleCommand _instantQuestTravel;
        private ReturnAllExplorersCommand _returnExplorers;
        private AutoLootRoomToggleCommand _autoLootRoom;
        private UnlimitedWastelandTeamsCommand _unlimitedTeams;
        private MaxLevelDwellersCommand _maxLevel;
        private AutoEquipBestGearCommand _autoEquip;
        private AutoEquipBestPetsCommand _autoEquipPets;
        private SellCommonRareGearCommand _sellCommonRare;
        private UnlimitedWastelandCarryCommand _unlimitedCarry;
        private InstantBarberAndCraftCommand _instantBarberCraft;
        private UnlockFpsToggleCommand _unlockFps;
        private VaultPerformanceBoostCommand _fpsBoost;
        private LanguageToggleCommand _langToggle;
        private BypassQuestRequirementsCommand _bypassQuestReqs;
        private AutoKillEnemiesToggleCommand _autoKill;
        private AutoCollectRewardsToggleCommand _autoCollect;
        private FreeShopToggleCommand _freeShop;
        private OpenAllLunchboxesCommand _openAllLunchboxes;
        private OpenAllPetCarriersCommand _openAllPetCarriers;
        private OpenAllMrHandyBoxesCommand _openAllMrHandy;
        private OpenAllBoxesCommand _openAllBoxes;
        private VaultAutoCollectToggleCommand _vaultAutoCollect;
        private UnlimitedRobotsPerFloorCommand _unlimitedRobots;
        private FreeAutoReviveToggleCommand _freeAutoRevive;
        private UnlimitedRoomCapacityCommand _unlimitedRoomCap;
        private VatsToggleBoostCommand _vatsBoost;
        private VatsToggleWarpCommand _vatsWarp;
        private VatsSetMultiplierCommand _vatsMult;
        private VatsSetAnimSpeedCommand _vatsAnim;
        private VatsAutoPauseIncidentsCommand _vatsPauseIncidents;
        private VatsAutoPauseStrangerCommand _vatsPauseStranger;
        private VatsToggleOverlayCommand _vatsOverlay;

        // Olay Yoneticisi (Event Manager)
        private EventStopAllCommand _eventStopAll;
        private EventTriggerRaidersCommand _eventRaiders;
        private EventTriggerDeathclawsCommand _eventDeathclaws;
        private EventTriggerAliensCommand _eventAliens;
        private EventTriggerGhoulsCommand _eventGhouls;
        private EventTriggerSynthsCommand _eventSynths;
        private EventTriggerEnclaveCommand _eventEnclave;
        private EventTriggerRadscorpionsCommand _eventRadscorpions;
        private EventTriggerMoleratsCommand _eventMolerats;
        private EventTriggerRadroachesCommand _eventRadroaches;
        private EventTriggerFireCommand _eventFire;
        private EventSpawnStrangerCommand _eventStranger;
        private EventSpawnBottleAndCappyCommand _eventBottleAndCappy;
        private EventAutoDefendToggleCommand _eventAutoDefend;
        private EventAutoTapVisitorsToggleCommand _eventAutoTapVisitors;
        private bool _registered;
        private bool _translated;
        private float _nextTry;
        private bool _gaveUpLogged;

        internal static bool IsTurkish = true;
        internal static int LanguageVersion = 0;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgLanguageIsTurkish;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgUnlimitedRobotsPerFloor;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgUnlimitedWastelandTeams;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgVaultAutoCollect;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgFreeAutoRevive;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgUnlimitedRoomCapacity;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgUnlimitedWastelandCarry;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgInstantBarberAndCraft;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgUnlockFps;
        internal static BepInEx.Configuration.ConfigEntry<bool> CfgVaultFpsBoost;
        internal static bool IsVaultFpsBoostEnabled
        {
            get { return CfgVaultFpsBoost != null && CfgVaultFpsBoost.Value; }
            set
            {
                if (CfgVaultFpsBoost != null)
                {
                    CfgVaultFpsBoost.Value = value;
                    VaultPerformanceBoostController.ApplyGlobalQuality(value);
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsUnlockFpsEnabled
        {
            get { return CfgUnlockFps != null && CfgUnlockFps.Value; }
            set
            {
                if (CfgUnlockFps != null)
                {
                    CfgUnlockFps.Value = value;
                    UnlockFpsPatch.ApplyNow(value);
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsInstantBarberAndCraftEnabled
        {
            get { return CfgInstantBarberAndCraft != null && CfgInstantBarberAndCraft.Value; }
            set
            {
                if (CfgInstantBarberAndCraft != null)
                {
                    CfgInstantBarberAndCraft.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsUnlimitedWastelandCarryEnabled
        {
            get { return CfgUnlimitedWastelandCarry != null && CfgUnlimitedWastelandCarry.Value; }
            set
            {
                if (CfgUnlimitedWastelandCarry != null)
                {
                    CfgUnlimitedWastelandCarry.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsUnlimitedRoomCapacityEnabled
        {
            get { return CfgUnlimitedRoomCapacity != null && CfgUnlimitedRoomCapacity.Value; }
            set
            {
                if (CfgUnlimitedRoomCapacity != null)
                {
                    CfgUnlimitedRoomCapacity.Value = value;
                    if (!value) UnlimitedRoomCapacityPatch.RestoreOriginalCaps();
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsFreeAutoReviveEnabled
        {
            get { return CfgFreeAutoRevive != null && CfgFreeAutoRevive.Value; }
            set
            {
                if (CfgFreeAutoRevive != null)
                {
                    CfgFreeAutoRevive.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsVaultAutoCollectEnabled
        {
            get { return CfgVaultAutoCollect != null && CfgVaultAutoCollect.Value; }
            set
            {
                if (CfgVaultAutoCollect != null)
                {
                    CfgVaultAutoCollect.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsUnlimitedWastelandTeamsEnabled
        {
            get { return CfgUnlimitedWastelandTeams != null && CfgUnlimitedWastelandTeams.Value; }
            set
            {
                if (CfgUnlimitedWastelandTeams != null)
                {
                    CfgUnlimitedWastelandTeams.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static bool IsUnlimitedRobotsPerFloorEnabled
        {
            get { return CfgUnlimitedRobotsPerFloor != null && CfgUnlimitedRobotsPerFloor.Value; }
            set
            {
                if (CfgUnlimitedRobotsPerFloor != null)
                {
                    CfgUnlimitedRobotsPerFloor.Value = value;
                    if (Instance != null && Instance.Config != null)
                    {
                        try { Instance.Config.Save(); } catch { }
                    }
                }
            }
        }
        internal static MenuPlugin Instance;
        internal static BepInEx.Logging.ManualLogSource Log;
        private static FieldInfo _fPersist = null;
        private static FieldInfo _fDecryptPassphrase = null;
        private static FieldInfo _fIvBytes = null;
        private static FieldInfo _fKeyBytes = null;
        private static FieldInfo _fFsDwellers = null;
        private static FieldInfo _fFsDwellerExps = null;
        private static FieldInfo _fFsDwellerStats = null;
        private static FieldInfo _fFsTrainingSlots = null;
        private static FieldInfo _fFsDwellerHappiness = null;
        internal static void SetPersistentSettings(global::CTDynamicModMenu.CTDynamicModMenu menu, bool val)
        {
            if (menu == null) return;
            try
            {
                if (_fPersist == null)
                    _fPersist = typeof(global::CTDynamicModMenu.CTDynamicModMenu).GetField("persistentSettings", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (_fPersist != null) _fPersist.SetValue(menu, val);
            }
            catch { }
        }

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            try
            {
                CfgLanguageIsTurkish = Config.Bind("Genel", "DilTurkce", true, "Mod menusu dili Turkce mi?");
                IsTurkish = CfgLanguageIsTurkish.Value;
                CfgUnlimitedRobotsPerFloor = Config.Bind("Genel", "SinirsizKatRobotu", false, "Her kata sadece 1 robot (Mr. Handy, Victor, Curie) sinirini kaldirir.");
                CfgUnlimitedWastelandTeams = Config.Bind("Genel", "SinirsizGorevVeKasif", false, "Ayni anda gonderilebilecek 3 gorev ekibi, 25 Corak Arazi kasifi ve 5 Mr. Handy sinirini kaldirir.");
                CfgVaultAutoCollect = Config.Bind("Genel", "VaultOtoToplama", false, "Tum Vault'taki hazir kaynak, egitim (SPECIAL), uretim (Crafting) ve sakin Level-Up ikonlarini otomatik toplar.");
                CfgFreeAutoRevive = Config.Bind("Genel", "UcretsizCanlandirmaVeRobotTamir", false, "Sakin canlandirma ve robot tamirini 0 Caps yapar; Vault'ta patlayan Mr. Handy/Victor/Curie robotlarini otomatik tamir eder.");
                CfgUnlimitedRoomCapacity = Config.Bind("Genel", "OdaBasinaSinirsizSakin", false, "Odalarin 2/4/6 sakin sinirini 30'a cikarir (egitim odalari ve Vault Kapisi savunmasi dahil).");
                CfgUnlimitedWastelandCarry = Config.Bind("Genel", "SinirsizCorakAraziCanta", false, "Corak Arazi kasiflerinin 100 esya ve Mr. Handy 5000 Caps sinirini kaldirir.");
                CfgInstantBarberAndCraft = Config.Bind("Genel", "AnindaBerberVeUretim", false, "Berber (Barber Shop) degisimlerini ve Tema/Silah/Kiyafet Atolyesi uretimlerini beklemeden aninda bitirir.");
                CfgUnlockFps = Config.Bind("Genel", "FpsKilidiniKaldir", false, "Oyunun 60 FPS sinirini kaldirir (Application.targetFrameRate = -1, vSyncCount = 0).");
                if (CfgUnlockFps.Value) UnlockFpsPatch.ApplyNow(true);
                CfgVaultFpsBoost = Config.Bind("Genel", "BuyukVaultFpsOptimizasyonu", false, "Ekran disindaki sakinlerin/robotlarin Animator ve SkinnedMesh hesaplamalarini durdurarak buyuk Vault'larda FPS'i artirir.");
                if (CfgVaultFpsBoost.Value) VaultPerformanceBoostController.ApplyGlobalQuality(true);
            }
            catch { }
            try
            {
                FalloutThemeManager.Initialize(Paths.ConfigPath);
                var harmony = new HarmonyLib.Harmony("com.halil.fsautoquest.theme");
                // Her HarmonyPatch sinifini ayri try/catch icinde uygula ki tek bir hata tema veya diger yamalari bozmasin
                foreach (var t in typeof(MenuPlugin).Assembly.GetTypes())
                {
                    if (t.GetCustomAttributes(typeof(HarmonyLib.HarmonyPatch), false).Length > 0)
                    {
                        try
                        {
                            harmony.CreateClassProcessor(t).Patch();
                        }
                        catch (Exception pex)
                        {
                            Logger.LogWarning("Harmony yama sinifi basarisiz (" + t.Name + "): " + pex.Message);
                        }
                    }
                }
                try
                {
                    var patchesType = Type.GetType("FSCheat.Patches, FSCheat");
                    if (patchesType != null)
                    {
                        const BindingFlags sFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                        _fDecryptPassphrase = patchesType.GetField("decryptPassphrase", sFlags);
                        _fIvBytes = patchesType.GetField("ivBytes", sFlags);
                        _fKeyBytes = patchesType.GetField("keyBytes", sFlags);
                        _fFsDwellers = patchesType.GetField("dwellers", sFlags);
                        _fFsDwellerExps = patchesType.GetField("dwellerExperiences", sFlags);
                        _fFsDwellerStats = patchesType.GetField("dwellerStats", sFlags);
                        _fFsTrainingSlots = patchesType.GetField("trainingSlots", sFlags);

                        var maxHappyType = Type.GetType("FSCheat.Cheats.MaxHappyDwellers, FSCheat");
                        if (maxHappyType != null)
                            _fFsDwellerHappiness = maxHappyType.GetField("dwellerHappinessList", sFlags);

                        int silenced = 0;
                        silenced += TryPatchPrefix(harmony, patchesType, "CyDecryptPostfix", "CyDecryptPostfixPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "DecryptPostfix", "SkipVoidPatchPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "CyGetVectorBytesPostfix", "CyGetVectorBytesPostfixPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "CyGetPassphraseBytesPostfix", "CyGetPassphraseBytesPostfixPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "AddDwellerToList", "AddDwellerToListPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "DwellerExperienceConstructorPatch", "DwellerExpCtorPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "DwellerStatsConstructorPatch", "DwellerStatsCtorPrefix");
                        silenced += TryPatchPrefix(harmony, patchesType, "TrainingSlotGetRef", "TrainingSlotGetRefPrefix");

                        // Vault yuklenirken/degistirilirken eski sahneden kalan olu Unity referanslarini temizle
                        var dmAwake = patchesType.GetMethod("DwellerManagerAwake", sFlags);
                        var dmCleanup = typeof(MenuPlugin).GetMethod("DwellerManagerAwakeCleanupPostfix", sFlags);
                        if (dmAwake != null && dmCleanup != null)
                        {
                            harmony.Patch(dmAwake, null, new HarmonyLib.HarmonyMethod(dmCleanup));
                        }

                        Logger.LogInfo("FSCheat log spam engellendi (" + silenced + " yama optimize edildi).");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning("FSCheat performans yamasi basarisiz: " + ex.Message);
                }
                try
                {
                    // VATS.dll yukluyse, her kare tum odalari refleksiyonla tarayan IsAnyIncidentActive metodunu O(1) hale getir
                    Type vatsType = null;
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try
                        {
                            vatsType = asm.GetType("VATS.SpeedBoostPlugin");
                            if (vatsType != null) break;
                        }
                        catch { }
                    }
                    if (vatsType != null)
                    {
                        var incidentMethod = vatsType.GetMethod("IsAnyIncidentActive", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                        var fastPrefix = typeof(MenuPlugin).GetMethod("VatsIsAnyIncidentActivePrefix", BindingFlags.Static | BindingFlags.NonPublic);
                        if (incidentMethod != null && fastPrefix != null)
                        {
                            harmony.Patch(incidentMethod, new HarmonyLib.HarmonyMethod(fastPrefix));
                            Logger.LogInfo("VATS oda taramasi O(1) EmergencyState kontrolune optimize edildi.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning("VATS IsAnyIncidentActive yamasi basarisiz: " + ex.Message);
                }
                Logger.LogInfo("Fallout Mod Menu temalari ve Harmony yamasi yuklendi.");
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Tema/Harmony yukleme hatasi: " + ex.Message);
            }

            _toggle = new AutoQuestToggleCommand();
            _autoReturn = new AutoReturnToggleCommand();
            _instantReturn = new InstantReturnToggleCommand();
            _instantQuestTravel = new InstantQuestTravelToggleCommand();
            _returnExplorers = new ReturnAllExplorersCommand();
            _autoLootRoom = new AutoLootRoomToggleCommand();
            _unlimitedTeams = new UnlimitedWastelandTeamsCommand();
            _maxLevel = new MaxLevelDwellersCommand();
            _autoEquip = new AutoEquipBestGearCommand();
            _autoEquipPets = new AutoEquipBestPetsCommand();
            _sellCommonRare = new SellCommonRareGearCommand();
            _unlimitedCarry = new UnlimitedWastelandCarryCommand();
            _instantBarberCraft = new InstantBarberAndCraftCommand();
            _unlockFps = new UnlockFpsToggleCommand();
            _fpsBoost = new VaultPerformanceBoostCommand();
            _langToggle = new LanguageToggleCommand();
            _bypassQuestReqs = new BypassQuestRequirementsCommand();
            _autoKill = new AutoKillEnemiesToggleCommand();
            _autoCollect = new AutoCollectRewardsToggleCommand();
            _freeShop = new FreeShopToggleCommand();
            _openAllLunchboxes = new OpenAllLunchboxesCommand();
            _openAllPetCarriers = new OpenAllPetCarriersCommand();
            _openAllMrHandy = new OpenAllMrHandyBoxesCommand();
            _openAllBoxes = new OpenAllBoxesCommand();
            _vaultAutoCollect = new VaultAutoCollectToggleCommand();
            _unlimitedRobots = new UnlimitedRobotsPerFloorCommand();
            _freeAutoRevive = new FreeAutoReviveToggleCommand();
            _unlimitedRoomCap = new UnlimitedRoomCapacityCommand();
            try
            {
                VatsController.Initialize(Config);
                _vatsBoost = new VatsToggleBoostCommand();
                _vatsWarp = new VatsToggleWarpCommand();
                _vatsMult = new VatsSetMultiplierCommand();
                _vatsAnim = new VatsSetAnimSpeedCommand();
                _vatsPauseIncidents = new VatsAutoPauseIncidentsCommand();
                _vatsPauseStranger = new VatsAutoPauseStrangerCommand();
                _vatsOverlay = new VatsToggleOverlayCommand();
            }
            catch (Exception ex)
            {
                Logger.LogWarning("VATS baslatma hatasi: " + ex.Message);
            }

            try
            {
                EventManagerController.Initialize(Config);
                _eventStopAll = new EventStopAllCommand();
                _eventRaiders = new EventTriggerRaidersCommand();
                _eventDeathclaws = new EventTriggerDeathclawsCommand();
                _eventAliens = new EventTriggerAliensCommand();
                _eventGhouls = new EventTriggerGhoulsCommand();
                _eventSynths = new EventTriggerSynthsCommand();
                _eventEnclave = new EventTriggerEnclaveCommand();
                _eventRadscorpions = new EventTriggerRadscorpionsCommand();
                _eventMolerats = new EventTriggerMoleratsCommand();
                _eventRadroaches = new EventTriggerRadroachesCommand();
                _eventFire = new EventTriggerFireCommand();
                _eventStranger = new EventSpawnStrangerCommand();
                _eventBottleAndCappy = new EventSpawnBottleAndCappyCommand();
                _eventAutoDefend = new EventAutoDefendToggleCommand();
                _eventAutoTapVisitors = new EventAutoTapVisitorsToggleCommand();
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Event Manager baslatma hatasi: " + ex.Message);
            }
            TryRegister();
        }

        private void Update()
        {
            try { VatsController.TickUpdate(); } catch { }
            try { EventManagerController.TickUpdate(); } catch { }
            try { LunchboxBulkOpener.TickUpdate(); } catch { }
            try { VaultAutoCollector.TickUpdate(); } catch { }
            try { FreeReviveAndAutoRepairPatch.TickAutoRepairRobots(); } catch { }
            try { InstantBarberAndCraftController.TickUpdate(); } catch { }
            try { VaultPerformanceBoostController.TickUpdate(); } catch { }
            if (_registered && _translated) return;
            if (Time.unscaledTime < _nextTry) return;
            _nextTry = Time.unscaledTime + 1f;
            TryRegister();
        }

        private void TryRegister()
        {
            try
            {
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu == null)
                {
                    if (!_gaveUpLogged)
                    {
                        _gaveUpLogged = true;
                        Logger.LogInfo("Mod menu henuz hazir degil, bekleniyor.");
                    }
                    return;
                }

                if (!_registered)
                {
                    SetPersistentSettings(menu, true);
                    menu.RegisterCommand(_toggle);
                    menu.RegisterCommand(_autoReturn);
                    menu.RegisterCommand(_instantReturn);
                    if (_instantQuestTravel != null) menu.RegisterCommand(_instantQuestTravel);
                    if (_returnExplorers != null) menu.RegisterCommand(_returnExplorers);
                    if (_autoLootRoom != null) menu.RegisterCommand(_autoLootRoom);
                    if (_unlimitedTeams != null) menu.RegisterCommand(_unlimitedTeams);
                    menu.RegisterCommand(_maxLevel);
                    if (_autoEquip != null) menu.RegisterCommand(_autoEquip);
                    if (_autoEquipPets != null) menu.RegisterCommand(_autoEquipPets);
                    if (_sellCommonRare != null) menu.RegisterCommand(_sellCommonRare);
                    if (_unlimitedCarry != null) menu.RegisterCommand(_unlimitedCarry);
                    if (_instantBarberCraft != null) menu.RegisterCommand(_instantBarberCraft);
                    if (_unlockFps != null) menu.RegisterCommand(_unlockFps);
                    if (_fpsBoost != null) menu.RegisterCommand(_fpsBoost);
                    menu.RegisterCommand(_langToggle);
                    menu.RegisterCommand(_bypassQuestReqs);
                    if (_autoKill != null) menu.RegisterCommand(_autoKill);
                    if (_autoCollect != null) menu.RegisterCommand(_autoCollect);
                    if (_freeShop != null) menu.RegisterCommand(_freeShop);
                    if (_openAllLunchboxes != null) menu.RegisterCommand(_openAllLunchboxes);
                    if (_openAllPetCarriers != null) menu.RegisterCommand(_openAllPetCarriers);
                    if (_openAllMrHandy != null) menu.RegisterCommand(_openAllMrHandy);
                    if (_openAllBoxes != null) menu.RegisterCommand(_openAllBoxes);
                    if (_vaultAutoCollect != null) menu.RegisterCommand(_vaultAutoCollect);
                    if (_unlimitedRobots != null) menu.RegisterCommand(_unlimitedRobots);
                    if (_freeAutoRevive != null) menu.RegisterCommand(_freeAutoRevive);
                    if (_unlimitedRoomCap != null) menu.RegisterCommand(_unlimitedRoomCap);
                    if (_vatsBoost != null) menu.RegisterCommand(_vatsBoost);
                    if (_vatsWarp != null) menu.RegisterCommand(_vatsWarp);
                    if (_vatsMult != null) menu.RegisterCommand(_vatsMult);
                    if (_vatsAnim != null) menu.RegisterCommand(_vatsAnim);
                    if (_vatsPauseIncidents != null) menu.RegisterCommand(_vatsPauseIncidents);
                    if (_vatsPauseStranger != null) menu.RegisterCommand(_vatsPauseStranger);
                    if (_vatsOverlay != null) menu.RegisterCommand(_vatsOverlay);

                    if (_eventStopAll != null) menu.RegisterCommand(_eventStopAll);
                    if (_eventRaiders != null) menu.RegisterCommand(_eventRaiders);
                    if (_eventDeathclaws != null) menu.RegisterCommand(_eventDeathclaws);
                    if (_eventAliens != null) menu.RegisterCommand(_eventAliens);
                    if (_eventGhouls != null) menu.RegisterCommand(_eventGhouls);
                    if (_eventSynths != null) menu.RegisterCommand(_eventSynths);
                    if (_eventEnclave != null) menu.RegisterCommand(_eventEnclave);
                    if (_eventRadscorpions != null) menu.RegisterCommand(_eventRadscorpions);
                    if (_eventMolerats != null) menu.RegisterCommand(_eventMolerats);
                    if (_eventRadroaches != null) menu.RegisterCommand(_eventRadroaches);
                    if (_eventFire != null) menu.RegisterCommand(_eventFire);
                    if (_eventStranger != null) menu.RegisterCommand(_eventStranger);
                    if (_eventBottleAndCappy != null) menu.RegisterCommand(_eventBottleAndCappy);
                    if (_eventAutoDefend != null) menu.RegisterCommand(_eventAutoDefend);
                    if (_eventAutoTapVisitors != null) menu.RegisterCommand(_eventAutoTapVisitors);
                    _registered = true;
                    Logger.LogInfo("FSAutoQuest ve Event Manager komutlari mod menuye kaydedildi.");
                }

                if (!_translated)
                {
                    ApplyTranslation(menu);
                    _translated = true;
                }
            }
            catch (Exception e)
            {
                Logger.LogWarning("Mod menu kaydi/cevirisi sirasinda hata: " + e.GetType().Name + " " + e.Message);
            }
        }

        internal static void ApplyTranslation(global::CTDynamicModMenu.CTDynamicModMenu menu)
        {
            try
            {
                var field = typeof(global::CTDynamicModMenu.CTDynamicModMenu).GetField("registeredCommands",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field == null) return;

                var list = field.GetValue(menu) as List<CustomCommand>;
                if (list == null || list.Count == 0) return;

                if (menu != null) { SetPersistentSettings(menu, true); }
                bool hasConfig = menu != null && menu.Config != null;
                bool prevSaveOnConfigSet = hasConfig ? menu.Config.SaveOnConfigSet : true;
                bool configBound = false;
                if (hasConfig)
                {
                    menu.Config.SaveOnConfigSet = false;
                }
                try
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        var cmd = list[i];
                        CustomCommand realCmd = (cmd is LocalizedCommand loc) ? loc.Inner : cmd;

                        // Yapilandirmayi geri yukle (Ingilizce orijinal anahtarla)
                        if (realCmd != null && realCmd.IsToggle && hasConfig)
                        {
                            try
                            {
                                string key = realCmd.Name + ": IsEnabled";
                                var entry = menu.Config.Bind<bool>("Command Settings", key, realCmd.IsEnabled, "Whether the command is enabled");
                                configBound = true;
                                if (entry != null && entry.Value != realCmd.IsEnabled)
                                {
                                    realCmd.IsEnabled = entry.Value;
                                }
                                if (cmd is LocalizedCommand locCmd)
                                {
                                    locCmd.IsEnabled = realCmd.IsEnabled;
                                }

                                // Eger hile kayitli olarak aciksa motor icinde calisir duruma getir
                                if (realCmd.IsEnabled)
                                {
                                    try { realCmd.Execute(new CommandInput()); } catch { }
                                }
                            }
                            catch { }
                        }

                        if (!(cmd is LocalizedCommand))
                        {
                            list[i] = new LocalizedCommand(cmd);
                        }
                    }
                }
                finally
                {
                    if (hasConfig)
                    {
                        menu.Config.SaveOnConfigSet = prevSaveOnConfigSet;
                        if (configBound)
                        {
                            try { menu.Config.Save(); } catch { }
                        }
                    }
                }

                // Baslangic kategorisi Settings ise ve Turkce aktifse Ayarlar yap
                var catField = typeof(global::CTDynamicModMenu.CTDynamicModMenu).GetField("selectedCategory",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (catField != null)
                {
                    string curCat = catField.GetValue(menu) as string;
                    if ((curCat == "Settings" || string.IsNullOrEmpty(curCat)) && IsTurkish)
                    {
                        catField.SetValue(menu, "Ayarlar");
                    }
                }

                if (Instance != null)
                {
                    Instance.Logger.LogInfo("Mod menudeki " + list.Count + " komut basariyla Turkcelestirildi.");
                }
            }
            catch (Exception ex)
            {
                if (Instance != null)
                    Instance.Logger.LogWarning("ApplyTranslation hatasi: " + ex.Message);
            }
        }

        internal static void ToggleLanguage()
        {
            IsTurkish = !IsTurkish;
            LanguageVersion++;
            if (CfgLanguageIsTurkish != null)
            {
                CfgLanguageIsTurkish.Value = IsTurkish;
                if (Instance != null && Instance.Config != null) { try { Instance.Config.Save(); } catch { } }
            }
            var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
            if (menu == null) return;

            var catField = typeof(global::CTDynamicModMenu.CTDynamicModMenu).GetField("selectedCategory",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (catField != null)
            {
                string curCat = catField.GetValue(menu) as string;
                if (IsTurkish)
                {
                    string tr = Localization.TranslateCategory(curCat);
                    catField.SetValue(menu, tr);
                }
                else
                {
                    string en = Localization.GetEnglishCategory(curCat);
                    catField.SetValue(menu, en);
                }
            }

            if (Instance != null)
            {
                Instance.Logger.LogInfo("Mod menu dili degistirildi: " + (IsTurkish ? "Turkce" : "English"));
            }
        }

        private static int TryPatchPrefix(HarmonyLib.Harmony harmony, Type targetType, string targetMethodName, string prefixMethodName)
        {
            try
            {
                const BindingFlags sFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                var target = targetType.GetMethod(targetMethodName, sFlags);
                var prefix = typeof(MenuPlugin).GetMethod(prefixMethodName, sFlags);
                if (target != null && prefix != null)
                {
                    harmony.Patch(target, new HarmonyLib.HarmonyMethod(prefix));
                    return 1;
                }
            }
            catch (Exception ex)
            {
                if (Log != null) Log.LogWarning("FSCheat yamasi basarisiz (" + targetMethodName + "): " + ex.Message);
            }
            return 0;
        }

        private static bool SkipVoidPatchPrefix()
        {
            return false;
        }

        private static bool CyDecryptPostfixPrefix([HarmonyLib.HarmonyArgument(1)] ref string passPhrase)
        {
            try
            {
                if (_fDecryptPassphrase != null)
                {
                    _fDecryptPassphrase.SetValue(null, passPhrase);
                }
            }
            catch { }
            return false;
        }

        private static bool CyGetVectorBytesPostfixPrefix([HarmonyLib.HarmonyArgument(0)] ref byte[] bytes)
        {
            try
            {
                if (_fIvBytes != null)
                {
                    _fIvBytes.SetValue(null, bytes);
                }
            }
            catch { }
            return false;
        }

        private static bool CyGetPassphraseBytesPostfixPrefix([HarmonyLib.HarmonyArgument(0)] ref byte[] bytes)
        {
            try
            {
                if (_fKeyBytes != null)
                {
                    _fKeyBytes.SetValue(null, bytes);
                }
            }
            catch { }
            return false;
        }

        private static bool AddDwellerToListPrefix([HarmonyLib.HarmonyArgument(0)] ref global::Dweller dweller)
        {
            try
            {
                var list = _fFsDwellers != null ? _fFsDwellers.GetValue(null) as List<global::Dweller> : null;
                if (list != null && dweller != null) list.Add(dweller);
            }
            catch { }
            return false;
        }

        private static bool DwellerExpCtorPrefix([HarmonyLib.HarmonyArgument(0)] global::DwellerExperience exp)
        {
            try
            {
                var list = _fFsDwellerExps != null ? _fFsDwellerExps.GetValue(null) as List<global::DwellerExperience> : null;
                if (list != null && exp != null) list.Add(exp);
            }
            catch { }
            return false;
        }

        private static bool DwellerStatsCtorPrefix([HarmonyLib.HarmonyArgument(0)] global::DwellerStats stats)
        {
            try
            {
                var list = _fFsDwellerStats != null ? _fFsDwellerStats.GetValue(null) as List<global::DwellerStats> : null;
                if (list != null && stats != null) list.Add(stats);
            }
            catch { }
            return false;
        }

        private static bool TrainingSlotGetRefPrefix([HarmonyLib.HarmonyArgument(0)] global::TrainingSlot slot)
        {
            try
            {
                var list = _fFsTrainingSlots != null ? _fFsTrainingSlots.GetValue(null) as List<global::TrainingSlot> : null;
                if (list != null && slot != null) list.Add(slot);
            }
            catch { }
            return false;
        }

        private static void DwellerManagerAwakeCleanupPostfix()
        {
            try
            {
                var dwellers = _fFsDwellers != null ? _fFsDwellers.GetValue(null) as List<global::Dweller> : null;
                if (dwellers != null) dwellers.RemoveAll(d => d == null);

                var exps = _fFsDwellerExps != null ? _fFsDwellerExps.GetValue(null) as List<global::DwellerExperience> : null;
                if (exps != null) exps.RemoveAll(e => e == null);

                var stats = _fFsDwellerStats != null ? _fFsDwellerStats.GetValue(null) as List<global::DwellerStats> : null;
                if (stats != null) stats.RemoveAll(s => s == null);

                var slots = _fFsTrainingSlots != null ? _fFsTrainingSlots.GetValue(null) as List<global::TrainingSlot> : null;
                if (slots != null) slots.RemoveAll(s => s == null);

                var happy = _fFsDwellerHappiness != null ? _fFsDwellerHappiness.GetValue(null) as List<global::DwellerHappiness> : null;
                if (happy != null) happy.RemoveAll(h => h == null);
            }
            catch { }
        }

        private static bool VatsIsAnyIncidentActivePrefix(ref bool __result)
        {
            __result = VatsController.IsVaultInEmergency();
            return false;
        }
    }

    /// <summary>
    /// Herhangi bir CustomCommand'i Turkce dil destegi ile saran proxy sinifi.
    /// </summary>
    internal class LocalizedCommand : CustomCommand
    {
        private readonly CustomCommand _inner;
        private readonly bool _isFsCheatMaxLevel;

        private int _nameLangVer = -1;
        private string _cachedRawName;
        private string _cachedName;

        private int _catLangVer = -1;
        private string _cachedRawCategory;
        private string _cachedCategory;

        private int _descLangVer = -1;
        private string _cachedRawDescName;
        private string _cachedRawDesc;
        private string _cachedDesc;

        public CustomCommand Inner { get { return _inner; } }

        public LocalizedCommand(CustomCommand inner)
        {
            _inner = inner;
            _isFsCheatMaxLevel = inner != null && inner.GetType().FullName.Contains("MaxLevelDwellers") && !(inner is MaxLevelDwellersCommand);
            if (inner != null)
            {
                base.IsEnabled = inner.IsEnabled;
                base.Keybind = inner.Keybind;
                base.RequireControlKey = inner.RequireControlKey;
                base.RequireAltKey = inner.RequireAltKey;
                base.RequireShiftKey = inner.RequireShiftKey;
            }
        }

        public override string Name
        {
            get
            {
                int ver = MenuPlugin.LanguageVersion;
                if (_isFsCheatMaxLevel)
                {
                    if (_nameLangVer == ver && _cachedName != null) return _cachedName;
                    _cachedName = MenuPlugin.IsTurkish
                        ? "Sakinleri Max Seviye Yap (FSCheat - Guvenli)"
                        : "Max Level Dwellers (Safe)";
                    _nameLangVer = ver;
                    return _cachedName;
                }
                string raw = _inner.Name;
                if (_nameLangVer == ver && object.ReferenceEquals(_cachedRawName, raw))
                    return _cachedName;
                _cachedRawName = raw;
                _cachedName = MenuPlugin.IsTurkish ? Localization.TranslateName(raw) : raw;
                _nameLangVer = ver;
                return _cachedName;
            }
        }

        public override string Category
        {
            get
            {
                int ver = MenuPlugin.LanguageVersion;
                string raw = _inner.Category;
                if (_catLangVer == ver && object.ReferenceEquals(_cachedRawCategory, raw))
                    return _cachedCategory;
                _cachedRawCategory = raw;
                _cachedCategory = MenuPlugin.IsTurkish
                    ? Localization.TranslateCategory(raw)
                    : Localization.GetEnglishCategory(raw);
                _catLangVer = ver;
                return _cachedCategory;
            }
        }

        public override string Description
        {
            get
            {
                int ver = MenuPlugin.LanguageVersion;
                if (_isFsCheatMaxLevel)
                {
                    if (_descLangVer == ver && _cachedDesc != null) return _cachedDesc;
                    _cachedDesc = MenuPlugin.IsTurkish
                        ? "Tum sakinleri guvenli sekilde maksimum (50) seviyeye cikarir (Cokme yapmaz)."
                        : "Safely sets all dwellers to maximum (50) level without crashing.";
                    _descLangVer = ver;
                    return _cachedDesc;
                }
                string rawName = _inner.Name;
                string rawDesc = _inner.Description;
                if (_descLangVer == ver && object.ReferenceEquals(_cachedRawDescName, rawName) && object.ReferenceEquals(_cachedRawDesc, rawDesc))
                    return _cachedDesc;
                _cachedRawDescName = rawName;
                _cachedRawDesc = rawDesc;
                _cachedDesc = MenuPlugin.IsTurkish
                    ? Localization.TranslateDescription(rawName, rawDesc)
                    : rawDesc;
                _descLangVer = ver;
                return _cachedDesc;
            }
        }

        public override string Format { get { return _inner.Format; } }
        public override string AlternativeFormat { get { return _inner.AlternativeFormat; } }

        public override bool IsToggle { get { return _inner.IsToggle; } }
        public override bool HasConfig { get { return _inner.HasConfig; } }
        public override bool PersistConfig { get { return _inner.PersistConfig; } }

        public new void SaveConfig()
        {
            if (_inner != null)
            {
                _inner.SaveConfig();
            }
            else
            {
                base.SaveConfig();
            }
        }

        public override bool IsEnabled
        {
            get { return _inner.IsEnabled; }
            set
            {
                _inner.IsEnabled = value;
                base.IsEnabled = value;
            }
        }

        public override KeyCode? Keybind
        {
            get { return _inner.Keybind; }
            set
            {
                _inner.Keybind = value;
                base.Keybind = value;
            }
        }

        public override bool RequireControlKey
        {
            get { return _inner.RequireControlKey; }
            set
            {
                _inner.RequireControlKey = value;
                base.RequireControlKey = value;
            }
        }

        public override bool RequireAltKey
        {
            get { return _inner.RequireAltKey; }
            set
            {
                _inner.RequireAltKey = value;
                base.RequireAltKey = value;
            }
        }

        public override bool RequireShiftKey
        {
            get { return _inner.RequireShiftKey; }
            set
            {
                _inner.RequireShiftKey = value;
                base.RequireShiftKey = value;
            }
        }

        public override void Execute(CommandInput message)
        {
            // FSCheat'in coken butonu tiklanirsa kendi guvenli metodumuzu calistir
            if (_isFsCheatMaxLevel)
            {
                AutoQuestPlugin.QueueMaxLevelDwellers();
                return;
            }
            _inner.Execute(message);
        }

        public override void LoadCustomConfig() { _inner.LoadCustomConfig(); }
        public override void SaveCustomConfig() { _inner.SaveCustomConfig(); }
    }

    /// <summary>
    /// Dil degistirme butonu.
    /// </summary>
    internal class LanguageToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Dil: Turkce (Degistir - EN)" : "Language: English (Switch - TR)"; }
        }

        public override string Description
        {
            get { return MenuPlugin.IsTurkish ? "Mod menusu dilini Turkce ve Ingilizce arasinda degistirir." : "Switches mod menu language between Turkish and English."; }
        }

        public override string Format { get { return "/lang"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Ayarlar" : "Settings"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            MenuPlugin.ToggleLanguage();
        }
    }

    /// <summary>Otomasyonu ac/kapa. Menude kirmizi = kapali, yesil = acik.</summary>
    internal class AutoQuestToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "Auto Quest"; }
        }
        public override string Description
        {
            get { return MenuPlugin.IsTurkish ? "Gorevleri arka planda otomatik tamamlar, esya toplar ve vaulta doner." : "Automatically completes quests in background."; }
        }
        public override string Format { get { return "/autoquest"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsEnabled; }
            set { AutoQuestPlugin.SetEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Gorev tamamlandiginda otomatik kasaya donmeyi kontrol eder.</summary>
    internal class AutoReturnToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Otomatik Kasaya Don" : "Auto Return to Vault"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorev bittiginde onay beklemeden kasaya doner. Kapaliysa 'Return to Vault' butonunu tiklamanizi bekler."
                    : "Automatically returns to vault when quest is done. If off, waits for you to click 'Return to Vault'.";
            }
        }
        public override string Format { get { return "/autoreturn"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsAutoReturnEnabled; }
            set { AutoQuestPlugin.SetAutoReturnEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Gorev bittiginde beklemeden ekibi aninda kapiya ulastirir.</summary>
    internal class InstantReturnToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Aninda Kapiya Ulas" : "Instant Return to Vault"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorev bittiginde saatlerce yurume suresini beklemeden ekibi aninda siginak kapisina ulastirir."
                    : "Instantly brings your quest team to the vault door without waiting for wasteland travel time.";
            }
        }
        public override string Format { get { return "/instantreturn"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsInstantReturnEnabled; }
            set { AutoQuestPlugin.SetInstantReturnEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Gorevlerin seviye, silah, kiyafet ve SPECIAL sartlarini kaldirir.</summary>
        /// <summary>Gorevdeki tum dusmanlari otomatik oldurur (Dost/diyalog NPC'lerine dokunmaz).</summary>
        /// <summary>Gorev ve kesif sonrasi cikan tarif parcasi ve odul pencerelerini otomatik toplar.</summary>
    internal class AutoCollectRewardsToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tarif / Odul Otomatik Topla" : "Auto-Collect Rewards & Recipes"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorev veya kesif sonrasi cikan tarif parcasi (Recipe Fragment), esya ve kutlama pencerelerini otomatik toplayip kapatir."
                    : "Automatically claims and dismisses post-quest recipe fragment, loot, and reward popup windows.";
            }
        }
        public override string Format { get { return "/autocollect"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsAutoCollectRewardsEnabled; }
            set { AutoQuestPlugin.SetAutoCollectRewardsEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal class AutoKillEnemiesToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Dusmanlari Otomatik Oldur" : "Auto-Kill Quest Enemies"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorevdeki tum dusman NPC'leri (yagmacilar, olum penceleri, akrepler vb.) otomatik olarak aninda oldurur. Dost ve diyalog NPC'lerine asla zarar vermez."
                    : "Instantly defeats all hostile enemy creatures (raiders, deathclaws, scorpions, etc.) in the quest. Never harms friendly or dialogue NPCs.";
            }
        }
        public override string Format { get { return "/autokill"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsAutoKillEnemiesEnabled; }
            set { AutoQuestPlugin.SetAutoKillEnemiesEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal class BypassQuestRequirementsCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Gorev Sartlarini Kaldir" : "Bypass Quest Requirements"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Seviye, silah, kiyafet ve SPECIAL sartlari olmadan tum gorevleri baslatmanizi saglar."
                    : "Allows starting any quest without meeting level, weapon, outfit, or SPECIAL requirements.";
            }
        }
        public override string Format { get { return "/bypassquestreqs"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get
            {
                return AutoQuestPlugin.CfgBypassQuestReqs != null && AutoQuestPlugin.CfgBypassQuestReqs.Value;
            }
            set
            {
                if (AutoQuestPlugin.CfgBypassQuestReqs != null)
                {
                    AutoQuestPlugin.CfgBypassQuestReqs.Value = value;
                }
            }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Magazadaki tum urunleri (pack'ler, Victor/Curie, Battle Pass) ucretsiz satin almayi acar/kapar.</summary>
    internal class FreeShopToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Magaza: Her Sey Ucretsiz" : "Free Shop Purchases"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Magazada 'Satin Al' butonuna bastiginizda odeme yapilmaz; urun icerigi dogrudan hesabiniza eklenir. Kapsam: tum pack'ler, karakter paketleri (Victor/Curie) ve Battle Pass yukseltmeleri."
                    : "When you press 'Buy' in the Shop, no payment is processed and the item is granted instantly. Covers all packs, character bundles (Victor/Curie) and Battle Pass upgrades.";
            }
        }
        public override string Format { get { return "/freepacks"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Magaza" : "Shop"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsFreeShopEnabled; }
            set { AutoQuestPlugin.IsFreeShopEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>
    /// Koleksiyondaki tum Vault-Tec Lunchbox (Regular) kutularini kasa donmadan, kare basina 4 kutu
    /// olacak sekilde oyunun kendi odul hattiyla (GenerateCards -> PrepareResults -> OnCardCollected) acar.
    /// </summary>
    internal static class LunchboxBulkOpener
    {
        private static readonly PropertyInfo _pAreCardsBeingOpened =
            typeof(global::LunchBoxCollectedWindow).GetProperty("AreCardsBeingOpened", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private static readonly Queue<global::LunchBox> _queue = new Queue<global::LunchBox>();
        private static int _openedBoxes;
        private static int _collectedCards;
        private static bool _running;
        private static string _activeLabelTr = "Vault-Tec Lunchbox";
        private static string _activeLabelEn = "Vault-Tec Lunchbox(es)";
        private const int BoxesPerFrame = 4;

        private static void Notify(string msg)
        {
            try
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogInfo("[LunchboxOpener] " + msg);
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu != null) menu.DisplayMessage(msg);
            }
            catch { }
        }

        public static void StartOpenAllRegular()
        {
            StartOpen(global::ELunchBoxType.Regular, "Vault-Tec Lunchbox", "Vault-Tec Lunchbox(es)");
        }

        public static void StartOpenAllPetCarriers()
        {
            StartOpen(global::ELunchBoxType.PetCarrier, "Pet Carrier", "Pet Carrier(s)");
        }

        public static void StartOpenAllMrHandy()
        {
            StartOpen(global::ELunchBoxType.MrHandy, "Mr. Handy", "Mr. Handy Box(es)");
        }

        public static void StartOpenAllBoxes()
        {
            StartOpen(null, "kutu (Tumu)", "box(es) (All Types)");
        }

        private static void StartOpen(global::ELunchBoxType? filterType, string labelTr, string labelEn)
        {
            if (_running && _queue.Count > 0)
            {
                Notify(MenuPlugin.IsTurkish
                    ? "Kutu acma islemi zaten devam ediyor (" + _queue.Count + " kaldi)..."
                    : "Box opening is already in progress (" + _queue.Count + " left)...");
                return;
            }

            if (!global::MonoSingleton<global::Vault>.IsInstanceValid || global::MonoSingleton<global::Vault>.Instance == null)
            {
                Notify(MenuPlugin.IsTurkish
                    ? "Sadece Vault (kasa) ekranindayken kullanilabilir."
                    : "Can only be used while inside your Vault.");
                return;
            }

            // Kart acma animasyonu devam ediyorsa yarida kesme
            if (global::MonoSingleton<global::VaultGUIManager>.IsInstanceValid)
            {
                var gui = global::MonoSingleton<global::VaultGUIManager>.Instance;
                if (gui != null && gui.m_LunchBoxCollectedWindow != null)
                {
                    var win = gui.m_LunchBoxCollectedWindow;
                    bool cardsOpening = false;
                    try
                    {
                        if (_pAreCardsBeingOpened != null)
                            cardsOpening = (bool)_pAreCardsBeingOpened.GetValue(win, null);
                    }
                    catch { }
                    if (cardsOpening)
                    {
                        Notify(MenuPlugin.IsTurkish
                            ? "Once ekrandaki acik kartlari toplayin."
                            : "Finish collecting the currently open cards first.");
                        return;
                    }
                    if (win.IsBeingShown)
                    {
                        try { win.Close(); } catch { }
                    }
                }
            }

            var vault = global::MonoSingleton<global::Vault>.Instance;
            var boxes = vault.LocalLunchBoxes;
            if (boxes == null || boxes.Count == 0)
            {
                Notify(MenuPlugin.IsTurkish
                    ? "Acilacak " + labelTr + " bulunamadi."
                    : "No " + labelEn + " found to open.");
                return;
            }

            _queue.Clear();
            for (int i = 0; i < boxes.Count; i++)
            {
                var b = boxes[i];
                if (b != null && (!filterType.HasValue || b.LunchBoxType == filterType.Value))
                {
                    _queue.Enqueue(b);
                }
            }

            if (_queue.Count == 0)
            {
                Notify(MenuPlugin.IsTurkish
                    ? "Acilacak " + labelTr + " bulunamadi."
                    : "No " + labelEn + " found to open.");
                return;
            }

            _openedBoxes = 0;
            _collectedCards = 0;
            _activeLabelTr = labelTr;
            _activeLabelEn = labelEn;
            _running = true;

            Notify(MenuPlugin.IsTurkish
                ? _queue.Count + " adet " + labelTr + " aciliyor..."
                : "Opening " + _queue.Count + " " + labelEn + "...");
        }

        public static void TickUpdate()
        {
            if (!_running) return;

            if (!global::MonoSingleton<global::Vault>.IsInstanceValid || global::MonoSingleton<global::Vault>.Instance == null)
            {
                _queue.Clear();
                _running = false;
                return;
            }

            var vault = global::MonoSingleton<global::Vault>.Instance;
            var localBoxes = vault.LocalLunchBoxes;
            int processed = 0;

            while (_queue.Count > 0 && processed < BoxesPerFrame)
            {
                var box = _queue.Dequeue();
                if (box == null || localBoxes == null || !localBoxes.Contains(box)) continue;

                try
                {
                    box.GenerateCards();
                    vault.RemoveLunchBox(box);

                    var cards = box.Cards;
                    if (cards != null)
                    {
                        for (int c = 0; c < cards.Count; c++)
                        {
                            var card = cards[c];
                            if (card == null) continue;
                            try
                            {
                                card.PrepareResults(box.LunchBoxType);
                                card.OnCardCollected();
                                _collectedCards++;
                            }
                            catch (Exception cex)
                            {
                                if (MenuPlugin.Log != null)
                                    MenuPlugin.Log.LogWarning("[LunchboxOpener] Kart toplama hatasi: " + cex.Message);
                            }
                        }
                    }

                    _openedBoxes++;
                    processed++;
                }
                catch (Exception ex)
                {
                    if (MenuPlugin.Log != null)
                        MenuPlugin.Log.LogWarning("[LunchboxOpener] Kutu acma hatasi: " + ex.Message);
                }
            }

            if (_queue.Count == 0)
            {
                _running = false;
                try
                {
                    if (global::MonoSingleton<global::VaultGUIManager>.IsInstanceValid)
                    {
                        var gui = global::MonoSingleton<global::VaultGUIManager>.Instance;
                        if (gui != null && gui.m_VaultHUD != null)
                        {
                            gui.m_VaultHUD.UpdateLunchBoxCollectionButton();
                        }
                    }
                }
                catch { }

                try
                {
                    if (global::MonoSingleton<global::TutorialManager>.IsInstanceValid)
                    {
                        global::MonoSingleton<global::TutorialManager>.Instance.OnLunchBoxOpened();
                    }
                }
                catch { }

                try
                {
                    global::SerializeHelper.Save(false, true);
                }
                catch { }

                Notify(MenuPlugin.IsTurkish
                    ? _openedBoxes + " " + _activeLabelTr + " acildi! (" + _collectedCards + " kart kasaya eklendi)"
                    : "Opened " + _openedBoxes + " " + _activeLabelEn + "! (" + _collectedCards + " cards collected)");
            }
        }
    }

    internal class OpenAllLunchboxesCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Vault-Tec Lunchboxlari Ac" : "Open All Vault-Tec Lunchboxes"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Koleksiyondaki tum Vault-Tec Lunchbox kutularini tek seferde, donma olmadan acar ve tum odulleri (sakin, silah, kiyafet, kaynak, kapak) kasaya ekler."
                    : "Opens all Vault-Tec Lunchboxes in your Collection at once without freezing and adds every reward (dwellers, weapons, outfits, resources, caps) to your vault.";
            }
        }
        public override string Format { get { return "/openlunchboxes"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Kaynaklar" : "Resources"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            LunchboxBulkOpener.StartOpenAllRegular();
        }
    }

    internal class OpenAllPetCarriersCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Pet Carrier Kutularini Ac" : "Open All Pet Carriers"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Koleksiyondaki tum Pet Carrier kutularini tek seferde, donma olmadan acar ve evcil hayvanlari envantere ekler."
                    : "Opens all Pet Carriers in your Collection at once without freezing and adds every pet to your inventory.";
            }
        }
        public override string Format { get { return "/openpetcarriers"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Kaynaklar" : "Resources"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            LunchboxBulkOpener.StartOpenAllPetCarriers();
        }
    }

    internal class OpenAllMrHandyBoxesCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Mr. Handy Kutularini Ac" : "Open All Mr. Handy Boxes"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Koleksiyondaki tum Mr. Handy kutularini tek seferde, donma olmadan acar."
                    : "Opens all Mr. Handy boxes in your Collection at once without freezing.";
            }
        }
        public override string Format { get { return "/openmrhandy"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Kaynaklar" : "Resources"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            LunchboxBulkOpener.StartOpenAllMrHandy();
        }
    }

    internal class OpenAllBoxesCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Kutulari Tek Seferde Ac" : "Open All Boxes (Every Type)"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Koleksiyondaki TUM kutulari (Lunchbox, Pet Carrier, Mr. Handy, Starter Pack, Victor/Curie vb.) tek seferde, donma olmadan acar."
                    : "Opens EVERY box in your Collection (Lunchboxes, Pet Carriers, Mr. Handy, Starter Packs, Victor/Curie, etc.) at once without freezing.";
            }
        }
        public override string Format { get { return "/openallboxes"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Kaynaklar" : "Resources"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            LunchboxBulkOpener.StartOpenAllBoxes();
        }
    }

    /// <summary>
    /// Tum Vault'taki hazir kaynak (ProductionRoom), uretim (CraftingRoom), egitim (TrainingRoom)
    /// ve sakin seviye atlama (DwellerExperience.LevelUP) ikonlarini saniyede 1 kez otomatik toplar.
    /// </summary>
    internal static class VaultAutoCollector
    {
        private static float _nextCollectTime;
        private static readonly FieldInfo _fTrainingSlots =
            typeof(global::TrainingRoom).GetField("m_slots", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private static readonly MethodInfo _mTrainingIconCb =
            typeof(global::TrainingSlot).GetMethod("IconPanelCallBack", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        public static void TickUpdate()
        {
            if (!MenuPlugin.IsVaultAutoCollectEnabled) return;
            if (Time.timeScale <= 0f) return;
            float now = Time.unscaledTime;
            if (now < _nextCollectTime) return;
            _nextCollectTime = now + 1.0f;

            // Sadece Vault sahnesinde calis (gorev sahnesinde calisma)
            if (global::MonoSingleton<global::QuestScene>.IsInstanceValid) return;
            if (!global::MonoSingleton<global::Vault>.IsInstanceValid) return;
            var vault = global::MonoSingleton<global::Vault>.Instance;
            if (vault == null) return;

            // 1. Odalar: Kaynak, Crafting ve SPECIAL Egitim
            var rooms = vault.Rooms;
            if (rooms != null)
            {
                for (int i = 0; i < rooms.Count; i++)
                {
                    var room = rooms[i];
                    if (room == null) continue;

                    var prod = room as global::ProductionRoom;
                    if (prod != null)
                    {
                        try
                        {
                            if (prod.CanResourcesBeCollected())
                            {
                                prod.CollectResources();
                            }
                        }
                        catch { }
                        continue;
                    }

                    var craft = room as global::CraftingRoom;
                    if (craft != null)
                    {
                        try
                        {
                            if (craft.IsWorkCompleted())
                            {
                                craft.CollectCraftingItem();
                            }
                        }
                        catch { }
                        continue;
                    }

                    var train = room as global::TrainingRoom;
                    if (train != null)
                    {
                        try
                        {
                            if (train.NeedsLevelUp && _fTrainingSlots != null && _mTrainingIconCb != null)
                            {
                                var slots = _fTrainingSlots.GetValue(train) as System.Collections.IList;
                                if (slots != null)
                                {
                                    for (int s = 0; s < slots.Count; s++)
                                    {
                                        var slot = slots[s] as global::TrainingSlot;
                                        if (slot != null && slot.NeedsLevelUp)
                                        {
                                            _mTrainingIconCb.Invoke(slot, null);
                                        }
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }
            }

            // 2. Sakinler: Bekleyen yesil Level-Up oklarini otomatik topla
            var dwellers = vault.Dwellers;
            if (dwellers != null)
            {
                for (int i = 0; i < dwellers.Count; i++)
                {
                    var d = dwellers[i];
                    if (d == null) continue;
                    try
                    {
                        if (d.Health != null && d.Health.PermaDeath) continue;
                        var exp = d.Experience;
                        if (exp != null && exp.NeedsLevelUp)
                        {
                            exp.LevelUP();
                            try { d.RemoveIconPanel(global::EDwellerIconPanelType.LevelUp); } catch { }
                        }
                    }
                    catch { }
                }
            }
        }
    }

    internal class VaultAutoCollectToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Vault Oto-Toplama & Seviye" : "Vault-Wide Auto-Collect & Level-Up"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Tum Vault'taki hazir kaynak (guc, su, yemek, stimpak, radaway), SPECIAL egitim, Crafting uretim ve sakinlerin uzerindeki yesil Level-Up oklarini otomatik toplar."
                    : "Automatically collects ready resources, completed SPECIAL training, finished Crafting items, and green dweller Level-Up arrows across the entire Vault.";
            }
        }
        public override string Format { get { return "/vaultautocollect"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Kaynaklar" : "Resources"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsVaultAutoCollectEnabled; }
            set { MenuPlugin.IsVaultAutoCollectEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "get_MaxMrHandyPerSector")]
    internal static class UnlimitedRobotsPerFloorPatch
    {
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix(ref int __result)
        {
            if (MenuPlugin.IsUnlimitedRobotsPerFloorEnabled)
            {
                __result = 999;
                return false;
            }
            return true;
        }
    }

    internal class UnlimitedRobotsPerFloorCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Kat Basina Sinirsiz Robot" : "Unlimited Robots Per Floor"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Her kata sadece 1 robot (Mr. Handy, Victor, Curie vb.) atama sinirini kaldirir. Ayni kata istediginiz kadar robot yerlestirebilirsiniz."
                    : "Removes the 'Only 1 Robot Per Floor' limit. Allows assigning unlimited robots (Mr. Handy, Victor, Curie, etc.) to the same floor.";
            }
        }
        public override string Format { get { return "/unlimitedrobots"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsUnlimitedRobotsPerFloorEnabled; }
            set { MenuPlugin.IsUnlimitedRobotsPerFloorEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    [HarmonyLib.HarmonyPatch]
    internal static class FreeReviveAndAutoRepairPatch
    {
        private static float _nextRepairCheckTime;

        [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "GetReviveTotalCostInVault")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_VaultCost(ref int __result)
        {
            if (MenuPlugin.IsFreeAutoReviveEnabled) { __result = 0; return false; }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "GetReviveTotalCostInWasteland")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_WastelandCost(ref int __result)
        {
            if (MenuPlugin.IsFreeAutoReviveEnabled) { __result = 0; return false; }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "GetReviveTotalCostInQuest")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_QuestCost(ref int __result)
        {
            if (MenuPlugin.IsFreeAutoReviveEnabled) { __result = 0; return false; }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "get_MrHandyReviveCost")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_MrHandyCost(ref int __result)
        {
            if (MenuPlugin.IsFreeAutoReviveEnabled) { __result = 0; return false; }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::DwellerParameters), "get_VictorReviveCost")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_VictorCost(ref int __result)
        {
            if (MenuPlugin.IsFreeAutoReviveEnabled) { __result = 0; return false; }
            return true;
        }

        public static void TickAutoRepairRobots()
        {
            if (!MenuPlugin.IsFreeAutoReviveEnabled) return;
            if (Time.timeScale <= 0f) return;
            float now = Time.unscaledTime;
            if (now < _nextRepairCheckTime) return;
            _nextRepairCheckTime = now + 1.5f;

            if (global::MonoSingleton<global::QuestScene>.IsInstanceValid) return;
            if (!global::MonoSingleton<global::Vault>.IsInstanceValid) return;
            var vault = global::MonoSingleton<global::Vault>.Instance;
            if (vault == null || vault.Rooms == null) return;

            var rooms = vault.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                var room = rooms[i];
                if (room == null) continue;
                var helpers = room.VaultHelperList;
                if (helpers == null || helpers.Count == 0) continue;

                for (int h = 0; h < helpers.Count; h++)
                {
                    var helper = helpers[h];
                    if (helper == null) continue;
                    try
                    {
                        if (helper.Death)
                        {
                            helper.ReviveActual(false);
                        }
                    }
                    catch { }
                }
            }
        }
    }

    internal class FreeAutoReviveToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Ucretsiz Canlandirma & Oto Robot Tamir" : "Free Revive & Auto-Repair Robots"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Tum sakin canlandirma ve robot tamir ucretlerini 0 Caps yapar; baskinlarda patlayan Mr. Handy, Victor ve Curie robotlarini aninda otomatik tamir eder."
                    : "Makes all dweller revives and robot repairs cost 0 Caps, and automatically repairs destroyed Mr. Handy, Victor, and Curie robots in your Vault.";
            }
        }
        public override string Format { get { return "/freerevive"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsFreeAutoReviveEnabled; }
            set { MenuPlugin.IsFreeAutoReviveEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    [HarmonyLib.HarmonyPatch]
    internal static class UnlimitedRoomCapacityPatch
    {
        private const int ExpandedRoomCap = 30;
        private static readonly Dictionary<global::RoomLevel, int> _origCaps = new Dictionary<global::RoomLevel, int>();
        private static int _rrIndex = 0;

        private static void EnsureExpanded(global::Room room)
        {
            if (!MenuPlugin.IsUnlimitedRoomCapacityEnabled || room == null) return;
            var lvl = room.CurrentLevelStats;
            if (lvl == null) return;
            if (lvl.m_maxDwellerCount <= 0) return; // Asansor / Overseer gibi sakin almayan odalari koru
            if (lvl.m_maxDwellerCount < ExpandedRoomCap)
            {
                if (!_origCaps.ContainsKey(lvl))
                    _origCaps[lvl] = lvl.m_maxDwellerCount;
                lvl.m_maxDwellerCount = ExpandedRoomCap;
            }
        }

        public static void RestoreOriginalCaps()
        {
            foreach (var kv in _origCaps)
            {
                if (kv.Key != null) kv.Key.m_maxDwellerCount = kv.Value;
            }
            _origCaps.Clear();
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Room), "CanAddDweller")]
        [HarmonyLib.HarmonyPrefix]
        private static void Prefix_CanAddDweller(global::Room __instance)
        {
            EnsureExpanded(__instance);
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Room), "AssignDweller")]
        [HarmonyLib.HarmonyPrefix]
        private static void Prefix_AssignDweller(global::Room __instance)
        {
            EnsureExpanded(__instance);
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Room), "IsAcceptingDweller")]
        [HarmonyLib.HarmonyPrefix]
        private static void Prefix_IsAcceptingDweller(global::Room __instance)
        {
            EnsureExpanded(__instance);
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Room), "AssignToRoomAndSendToNode")]
        [HarmonyLib.HarmonyPrefix]
        private static void Prefix_AssignToRoomAndSendToNode(global::Room __instance)
        {
            EnsureExpanded(__instance);
        }

        [HarmonyLib.HarmonyPatch(typeof(global::RoomDwellerPositionPack), "GetFirstAvailablePoint")]
        [HarmonyLib.HarmonyPostfix]
        private static void Postfix_GetFirstAvailablePoint(global::RoomDwellerPositionPack __instance, ref global::RoomDwellerPosition __result)
        {
            if (!MenuPlugin.IsUnlimitedRoomCapacityEnabled || __result != null || __instance == null) return;
            var list = __instance.m_dwellerPositions;
            if (list == null || list.Count == 0) return;
            for (int tries = 0; tries < list.Count; tries++)
            {
                int idx = (_rrIndex++) % list.Count;
                if (idx < 0) idx = 0;
                var pos = list[idx];
                if (pos != null)
                {
                    __result = pos;
                    return;
                }
            }
        }
    }

    internal class UnlimitedRoomCapacityCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Oda Basina Sinirsiz Sakin" : "Unlimited Dwellers Per Room"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Odalardaki maksimum 2/4/6 sakin sinirini 30'a cikarir. Egitim odalari ve Vault Kapisi savunmasi dahil istediginiz odaya daha fazla sakin koyabilirsiniz."
                    : "Raises the per-room dweller limit (2/4/6) up to 30 dwellers per room, including Training Rooms and Vault Entrance defense.";
            }
        }
        public override string Format { get { return "/unlimitedroom"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsUnlimitedRoomCapacityEnabled; }
            set { MenuPlugin.IsUnlimitedRoomCapacityEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal class InstantQuestTravelToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Goreve Aninda Varis" : "Instant Quest Travel"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorev ekibini yola cikardiginizda saatlerce gidis suresini beklemeden aninda gorev konumuna ulastirir (ENTER aninda acilir)."
                    : "Skips the outbound quest travel timer so your quest team reaches the quest location immediately.";
            }
        }
        public override string Format { get { return "/instantquesttravel"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsInstantQuestTravelEnabled; }
            set { AutoQuestPlugin.SetInstantQuestTravelEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal class AutoLootRoomToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Girilen Odadaki Lootlari Oto Topla" : "Auto-Loot Entered Quest Rooms"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Gorevde bir odaya girdiginizde parlayan dolap/kasa konteynerlerini ve olu dusman cesetlerindeki lootlari tiklamadan otomatik toplar (Otomatik Gorev kapali olsa bile calisir)."
                    : "Automatically collects glowing containers and dead enemy corpse drops whenever you enter a quest room (works even with Auto Quest turned off).";
            }
        }
        public override string Format { get { return "/autolootroom"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return AutoQuestPlugin.IsAutoLootRoomEnabled; }
            set { AutoQuestPlugin.SetAutoLootRoomEnabled(value); }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    [HarmonyLib.HarmonyPatch]
    internal static class UnlimitedWastelandTeamsPatch
    {
        [HarmonyLib.HarmonyPatch(typeof(global::Wasteland), "IsQuestTeamLimitReached")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_IsQuestTeamLimitReached(ref bool __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandTeamsEnabled)
            {
                __result = false;
                return false;
            }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Wasteland), "IsWastelandLimitReached")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_IsWastelandLimitReached(ref bool __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandTeamsEnabled)
            {
                __result = false;
                return false;
            }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Wasteland), "get_MaxMrHandy")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_GetMaxMrHandy(ref int __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandTeamsEnabled)
            {
                __result = 999;
                return false;
            }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::Wasteland), "get_CanSendMrHandy")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_GetCanSendMrHandy(ref bool __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandTeamsEnabled)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    internal class UnlimitedWastelandTeamsCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Sinirsiz Gorev Ekibi & Kasif" : "Unlimited Quest Teams & Explorers"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Ayni anda gonderilebilecek 3 gorev ekibi, 25 Corak Arazi kasifi ve 5 Mr. Handy sinirini tamamen kaldirir."
                    : "Removes the 3-quest-team, 25-Wasteland-explorer, and 5-Mr. Handy Wasteland limits so you can send unlimited teams at once.";
            }
        }
        public override string Format { get { return "/unlimitedteams"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsUnlimitedWastelandTeamsEnabled; }
            set { MenuPlugin.IsUnlimitedWastelandTeamsEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal class ReturnAllExplorersCommand : CustomCommand
    {
        private static readonly MethodInfo _mSkipReturningTime =
            typeof(global::WastelandTeam).GetMethod("SkipReturningTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Tum Kasifleri Aninda Geri Getir" : "Instant Return All Explorers"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Corak Arazideki (Wasteland) tum kesif sakinlerini ve Mr. Handy robotlarini aninda geri cagirip siginak kapisina ulastirir."
                    : "Recalls all Wasteland explorers (including Mr. Handy robots) and skips their return travel so they arrive at the Vault door immediately.";
            }
        }
        public override string Format { get { return "/returnexplorers"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Otomatik Gorev" : "FSAutoQuest"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            try
            {
                if (!global::MonoSingleton<global::Wasteland>.IsInstanceValid || global::MonoSingleton<global::Wasteland>.Instance == null)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Sadece Vault (kasa) ekranindayken kullanilabilir."
                        : "Can only be used while inside your Vault.");
                    return;
                }

                var teams = global::MonoSingleton<global::Wasteland>.Instance.Teams;
                if (teams == null || teams.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Corak Arazide aktif kasif bulunamadi."
                        : "No active Wasteland explorers found.");
                    return;
                }

                int count = 0;
                for (int i = 0; i < teams.Count; i++)
                {
                    var t = teams[i];
                    if (t == null) continue;
                    if (t.IsQuest()) continue;

                    var st = t.Status;
                    if (st == global::EWastelandTeamStatus.Exploring)
                    {
                        t.RecallToVault(false);
                        if (_mSkipReturningTime != null) _mSkipReturningTime.Invoke(t, null);
                        count++;
                    }
                    else if (st == global::EWastelandTeamStatus.ReturningToVault)
                    {
                        if (_mSkipReturningTime != null) _mSkipReturningTime.Invoke(t, null);
                        count++;
                    }
                }

                if (count > 0)
                {
                    try { global::SerializeHelper.Save(false, true); } catch { }
                    Notify(MenuPlugin.IsTurkish
                        ? count + " kasif aninda siginak kapisina ulastirildi!"
                        : count + " Wasteland explorer(s) returned to the Vault door immediately!");
                }
                else
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Geri cagrilacak Corak Arazi kasifi bulunamadi."
                        : "No Wasteland explorers to recall.");
                }
            }
            catch (Exception ex)
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogWarning("ReturnAllExplorers hatasi: " + ex.Message);
            }
        }

        private static void Notify(string msg)
        {
            try
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogInfo("[Explorers] " + msg);
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu != null) menu.DisplayMessage(msg);
            }
            catch { }
        }
    }
    internal class MaxLevelDwellersCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Sakinleri Max Seviye Yap" : "Max Level Dwellers"; }
        }
        public override string Description
        {
            get { return MenuPlugin.IsTurkish ? "Tum sakinleri donma veya hata olmadan 50. seviyeye cikarir." : "Safely sets all dwellers to max level without lag."; }
        }
        public override string Format { get { return "/maxlevel"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        public override void Execute(CommandInput message)
        {
            AutoQuestPlugin.QueueMaxLevelDwellers();
        }
    }

    /// <summary>
    /// Tum Vault sakinlerine envanterdeki en yuksek hasarli silahlari ve calistiklari odanin
    /// SPECIAL istatistigine en uygun kiyafetleri (cinsiyet uyumlulugu korunarak) otomatik giydirir.
    /// </summary>
    internal class AutoEquipBestGearCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "En Iyi Ekipmani Oto Giydir" : "Auto-Equip Best Gear"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Tum Vault sakinlerine envanterdeki en yuksek hasarli silahlari ve calistiklari odanin SPECIAL'ina (Guc->S, Su->P, Yemek->A vb.) en uygun kiyafetleri otomatik giydirir."
                    : "Automatically equips all Vault dwellers with the highest-damage weapons and best room-matched SPECIAL outfits from your inventory (respecting gender rules).";
            }
        }
        public override string Format { get { return "/autoequip"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        private static void Notify(string msg)
        {
            try
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogInfo("[AutoEquip] " + msg);
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu != null) menu.DisplayMessage(msg);
            }
            catch { }
        }

        private static float GetWeaponAvgDamage(global::DwellerItem item)
        {
            if (item == null) return 0f;
            var data = item.GetItemData() as global::DwellerWeaponItem;
            return data != null ? data.AverageDamage : 0f;
        }

        private static int ScoreOutfit(global::DwellerOutfitItem data, global::ESpecialStat roomStat)
        {
            if (data == null) return 0;
            if (roomStat != global::ESpecialStat.None && roomStat != global::ESpecialStat.Max)
            {
                return data.GetStatIncreaseForSpecial(roomStat) * 100 + data.TotalStatIncrease;
            }
            return data.TotalStatIncrease;
        }

        private static bool IsOutfitValidForDweller(global::DwellerOutfitItem data, global::Dweller d)
        {
            if (data == null || d == null) return false;
            try
            {
                return data.GetOutfitByGender(d.m_gender) != null;
            }
            catch
            {
                return false;
            }
        }

        public override void Execute(CommandInput message)
        {
            try
            {
                if (global::MonoSingleton<global::QuestScene>.IsInstanceValid
                    || !global::MonoSingleton<global::Vault>.IsInstanceValid
                    || global::MonoSingleton<global::Vault>.Instance == null)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Sadece Vault (kasa) ekranindayken kullanilabilir."
                        : "Can only be used while inside your Vault.");
                    return;
                }

                var vault = global::MonoSingleton<global::Vault>.Instance;
                var inv = vault.Inventory;
                var allDwellers = vault.Dwellers;
                if (inv == null || allDwellers == null || allDwellers.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Uygun sakin veya envanter bulunamadi."
                        : "No eligible dwellers or inventory found.");
                    return;
                }

                // Uygun Vault sakinlerini topla (olu, cocuk veya disarida/gorevde olanlari atla)
                var eligible = new List<global::Dweller>(allDwellers.Count);
                for (int i = 0; i < allDwellers.Count; i++)
                {
                    var d = allDwellers[i];
                    if (d == null) continue;
                    if (d.IsChild) continue;
                    if (d.MyWastelandTeam != null) continue;
                    if (d.Health != null && d.Health.PermaDeath) continue;
                    eligible.Add(d);
                }

                if (eligible.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Ekipman giydirilecek uygun sakin bulunamadi."
                        : "No eligible Vault dwellers to equip.");
                    return;
                }

                // Kapi nobetcileri ve ust kat sakinleri once gelsin (baskin savunmasi icin en guclu silahlar ust katlara)
                eligible.Sort((a, b) =>
                {
                    int pa = a.WorkingRoom != null && a.WorkingRoom.RoomType == global::ERoomType.Entrance ? 0 : 1;
                    int pb = b.WorkingRoom != null && b.WorkingRoom.RoomType == global::ERoomType.Entrance ? 0 : 1;
                    if (pa != pb) return pa.CompareTo(pb);
                    float ya = a.transform != null ? a.transform.position.y : 0f;
                    float yb = b.transform != null ? b.transform.position.y : 0f;
                    return yb.CompareTo(ya);
                });

                int weaponsEquipped = 0;
                int outfitsEquipped = 0;

                // 1. SILAHLAR: Envanterdeki en yuksek hasarli silahlari dagit
                var weaponPool = new List<global::DwellerItem>();
                var rawWeapons = inv.GetItemsOfType(global::EItemType.Weapon, false);
                if (rawWeapons != null)
                {
                    for (int i = 0; i < rawWeapons.Count; i++)
                    {
                        var w = rawWeapons[i];
                        if (w != null && w.Owner == null && w.GetItemData() is global::DwellerWeaponItem)
                            weaponPool.Add(w);
                    }
                }

                if (weaponPool.Count > 0)
                {
                    for (int i = 0; i < eligible.Count; i++)
                    {
                        var d = eligible[i];
                        float curDmg = GetWeaponAvgDamage(d.EquippedWeapon);

                        int bestIdx = -1;
                        float bestDmg = curDmg + 0.01f;
                        for (int w = 0; w < weaponPool.Count; w++)
                        {
                            float dmg = GetWeaponAvgDamage(weaponPool[w]);
                            if (dmg > bestDmg)
                            {
                                bestDmg = dmg;
                                bestIdx = w;
                            }
                        }

                        if (bestIdx >= 0)
                        {
                            var chosen = weaponPool[bestIdx];
                            weaponPool.RemoveAt(bestIdx);
                            var prev = d.EquippedWeapon;

                            try
                            {
                                inv.RemoveItem(chosen);
                                d.EquipWeapon(chosen);
                                weaponsEquipped++;

                                // Eski silah envantere donduyse havuza geri ekle (daha dusuk silahli sakinler kullansin)
                                if (prev != null && prev != chosen && prev.Owner == null && inv.Items != null && inv.Items.Contains(prev))
                                {
                                    weaponPool.Add(prev);
                                }
                            }
                            catch { }
                        }
                    }
                }

                // 2. KIYAFETLER: Calistigi odanin SPECIAL'ina en uygun kiyafeti giydir (cinsiyet uyumlu)
                var outfitPool = new List<global::DwellerItem>();
                var rawOutfits = inv.GetItemsOfType(global::EItemType.Outfit, false);
                if (rawOutfits != null)
                {
                    for (int i = 0; i < rawOutfits.Count; i++)
                    {
                        var o = rawOutfits[i];
                        if (o != null && o.Owner == null && o.GetItemData() is global::DwellerOutfitItem)
                            outfitPool.Add(o);
                    }
                }

                if (outfitPool.Count > 0)
                {
                    // Once belirli bir SPECIAL isteyen uretim odalarindaki sakinlere oncelik ver
                    eligible.Sort((a, b) =>
                    {
                        var sa = a.WorkingRoom != null ? a.WorkingRoom.GetRoomSpecialStat() : global::ESpecialStat.None;
                        var sb = b.WorkingRoom != null ? b.WorkingRoom.GetRoomSpecialStat() : global::ESpecialStat.None;
                        int pa = (sa != global::ESpecialStat.None && sa != global::ESpecialStat.Max) ? 0 : 1;
                        int pb = (sb != global::ESpecialStat.None && sb != global::ESpecialStat.Max) ? 0 : 1;
                        return pa.CompareTo(pb);
                    });

                    for (int i = 0; i < eligible.Count; i++)
                    {
                        var d = eligible[i];
                        var roomStat = d.WorkingRoom != null ? d.WorkingRoom.GetRoomSpecialStat() : global::ESpecialStat.None;
                        var curData = d.EquippedOutfit != null ? d.EquippedOutfit.GetItemData() as global::DwellerOutfitItem : null;
                        int curScore = ScoreOutfit(curData, roomStat);

                        int bestIdx = -1;
                        int bestScore = curScore;
                        for (int o = 0; o < outfitPool.Count; o++)
                        {
                            var candData = outfitPool[o].GetItemData() as global::DwellerOutfitItem;
                            if (!IsOutfitValidForDweller(candData, d)) continue;
                            int sc = ScoreOutfit(candData, roomStat);
                            if (sc > bestScore)
                            {
                                bestScore = sc;
                                bestIdx = o;
                            }
                        }

                        if (bestIdx >= 0)
                        {
                            var chosen = outfitPool[bestIdx];
                            outfitPool.RemoveAt(bestIdx);
                            var prev = d.EquippedOutfit;

                            try
                            {
                                inv.RemoveItem(chosen);
                                d.EquipOutfit(chosen, true);
                                outfitsEquipped++;

                                if (prev != null && prev != chosen && prev.Owner == null && inv.Items != null && inv.Items.Contains(prev))
                                {
                                    outfitPool.Add(prev);
                                }
                            }
                            catch { }
                        }
                    }
                }

                if (weaponsEquipped > 0 || outfitsEquipped > 0)
                {
                    try { global::SerializeHelper.Save(false, true); } catch { }
                    Notify(MenuPlugin.IsTurkish
                        ? "Oto-Ekipman tamamlandi: " + weaponsEquipped + " silah, " + outfitsEquipped + " kiyafet yukseltildi!"
                        : "Auto-Equip complete: " + weaponsEquipped + " weapon(s) and " + outfitsEquipped + " outfit(s) upgraded!");
                }
                else
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Tum sakinler zaten envanterdeki en iyi ekipmana sahip."
                        : "All dwellers already have the best gear available in your inventory.");
                }
            }
            catch (Exception ex)
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogWarning("AutoEquip hatasi: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Envanterdeki bosta duran en iyi Evcil Hayvanlari (Legendary -> Rare -> Common, yuksek bonus oncelikli)
    /// kapi nobetcileri ve ust katlardan baslayarak tum uygun Vault sakinlerine otomatik dagitir.
    /// </summary>
    internal class AutoEquipBestPetsCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "En Iyi Petleri Oto Dagit" : "Auto-Equip Best Pets"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Envanterdeki bosta duran en iyi evcil hayvanlari (Legendary -> Rare -> Common) kapi nobetcileri ve ust katlardan baslayarak Vault sakinlerine otomatik dagitir."
                    : "Automatically distributes the best available Pets from your inventory (Legendary -> Rare -> Common) to Vault dwellers, prioritizing Vault Entrance and upper floors.";
            }
        }
        public override string Format { get { return "/autoequippets"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Sakinler" : "Dwellers"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        private static void Notify(string msg)
        {
            try
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogInfo("[AutoEquipPets] " + msg);
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu != null) menu.DisplayMessage(msg);
            }
            catch { }
        }

        private static float ScorePet(global::DwellerItem item)
        {
            if (item == null || item.ExtraData == null) return -1f;
            var data = item.GetItemData() as global::DwellerPetItem;
            if (data == null) return -1f;
            float rarityScore = (int)data.ItemRarity * 1000f;
            var petUnique = item.ExtraData as global::PetUniqueData;
            float bonusScore = petUnique != null ? petUnique.BonusValue : 0f;
            return rarityScore + bonusScore;
        }

        public override void Execute(CommandInput message)
        {
            try
            {
                if (global::MonoSingleton<global::QuestScene>.IsInstanceValid
                    || !global::MonoSingleton<global::Vault>.IsInstanceValid
                    || global::MonoSingleton<global::Vault>.Instance == null)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Sadece Vault (kasa) ekranindayken kullanilabilir."
                        : "Can only be used while inside your Vault.");
                    return;
                }

                var vault = global::MonoSingleton<global::Vault>.Instance;
                var inv = vault.Inventory;
                var allDwellers = vault.Dwellers;
                if (inv == null || allDwellers == null || allDwellers.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Uygun sakin veya envanter bulunamadi."
                        : "No eligible dwellers or inventory found.");
                    return;
                }

                var petPool = new List<global::DwellerItem>();
                var rawPets = inv.GetItemsOfType(global::EItemType.Pet, false);
                if (rawPets != null)
                {
                    for (int i = 0; i < rawPets.Count; i++)
                    {
                        var p = rawPets[i];
                        if (p != null && p.Owner == null && p.ExtraData != null && p.GetItemData() is global::DwellerPetItem)
                            petPool.Add(p);
                    }
                }

                if (petPool.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Envanterde bosta evcil hayvan (Pet) bulunamadi."
                        : "No available Pets found in your inventory.");
                    return;
                }

                var eligible = new List<global::Dweller>(allDwellers.Count);
                for (int i = 0; i < allDwellers.Count; i++)
                {
                    var d = allDwellers[i];
                    if (d == null || d.IsChild || d.MyWastelandTeam != null) continue;
                    if (d.Health != null && d.Health.PermaDeath) continue;
                    eligible.Add(d);
                }

                // Kapi nobetcileri ve ust katlar once gelsin
                eligible.Sort((a, b) =>
                {
                    int pa = a.WorkingRoom != null && a.WorkingRoom.RoomType == global::ERoomType.Entrance ? 0 : 1;
                    int pb = b.WorkingRoom != null && b.WorkingRoom.RoomType == global::ERoomType.Entrance ? 0 : 1;
                    if (pa != pb) return pa.CompareTo(pb);
                    float ya = a.transform != null ? a.transform.position.y : 0f;
                    float yb = b.transform != null ? b.transform.position.y : 0f;
                    return yb.CompareTo(ya);
                });

                int equipped = 0;
                for (int i = 0; i < eligible.Count && petPool.Count > 0; i++)
                {
                    var d = eligible[i];
                    bool alreadyHasPet = d.EquippedPet != null;
                    if (!alreadyHasPet && d.WorkingRoom != null && !d.WorkingRoom.CanDwellerWithPetBeAssigned())
                        continue;

                    float curScore = alreadyHasPet ? ScorePet(d.EquippedPet) : -1f;
                    int bestIdx = -1;
                    float bestScore = curScore + 0.01f;
                    for (int p = 0; p < petPool.Count; p++)
                    {
                        float sc = ScorePet(petPool[p]);
                        if (sc > bestScore)
                        {
                            bestScore = sc;
                            bestIdx = p;
                        }
                    }

                    if (bestIdx >= 0)
                    {
                        var chosen = petPool[bestIdx];
                        petPool.RemoveAt(bestIdx);
                        var prev = d.EquippedPet;

                        try
                        {
                            inv.RemoveItem(chosen);
                            d.EquipPet(chosen, false);
                            equipped++;

                            if (prev != null && prev != chosen && prev.Owner == null && prev.ExtraData != null && inv.Items != null && inv.Items.Contains(prev))
                            {
                                petPool.Add(prev);
                            }
                        }
                        catch { }
                    }
                }

                if (equipped > 0)
                {
                    try { global::SerializeHelper.Save(false, true); } catch { }
                    Notify(MenuPlugin.IsTurkish
                        ? equipped + " sakin icin en iyi evcil hayvan (Pet) otomatik dagitildi!"
                        : "Auto-Equipped best Pets on " + equipped + " dweller(s)!");
                }
                else
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Uygun oda pet kontenjani veya daha iyi Pet bulunamadi."
                        : "No available room pet slots or better Pets found.");
                }
            }
            catch (Exception ex)
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogWarning("AutoEquipPets hatasi: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Envanterdeki giyilmemis tum Common / Normal / Rare silah ve kiyafetleri tek tikla Caps'e cevirir.
    /// Legendary esyalara, giyili ekipmanlara, petlere, hurdalara ve tariflere asla dokunmaz.
    /// </summary>
    internal class SellCommonRareGearCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Common/Rare Ekipmanlari Sat" : "Sell All Common & Rare Gear"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Envanterdeki giyilmemis tum Common, Normal ve Rare silah/kiyafetleri tek tikla Caps'e cevirir. Legendary, giyili esya, Pet, hurda ve tariflere dokunmaz."
                    : "Sells all unequipped Common, Normal, and Rare weapons & outfits in your inventory for Caps. Never touches Legendary gear, equipped items, Pets, Junk, or Recipes.";
            }
        }
        public override string Format { get { return "/selljunkgear"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Esyalar" : "Items"; } }

        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }

        private static void Notify(string msg)
        {
            try
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogInfo("[SellGear] " + msg);
                var menu = global::CTDynamicModMenu.CTDynamicModMenu.Instance;
                if (menu != null) menu.DisplayMessage(msg);
            }
            catch { }
        }

        public override void Execute(CommandInput message)
        {
            try
            {
                if (global::MonoSingleton<global::QuestScene>.IsInstanceValid
                    || !global::MonoSingleton<global::Vault>.IsInstanceValid
                    || global::MonoSingleton<global::Vault>.Instance == null)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Sadece Vault (kasa) ekranindayken kullanilabilir."
                        : "Can only be used while inside your Vault.");
                    return;
                }

                var vault = global::MonoSingleton<global::Vault>.Instance;
                var inv = vault.Inventory;
                if (inv == null || inv.Items == null || inv.Items.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Envanterde satilacak Common/Rare ekipman bulunamadi."
                        : "No Common/Rare gear found to sell.");
                    return;
                }

                var toSell = new List<global::DwellerItem>();
                int totalCaps = 0;

                for (int i = 0; i < inv.Items.Count; i++)
                {
                    var item = inv.Items[i];
                    if (item == null || item.Owner != null || item.IsRecipe()) continue;

                    var type = item.ItemType;
                    if (type != global::EItemType.Weapon && type != global::EItemType.Outfit) continue;

                    var data = item.GetItemData();
                    if (data == null) continue;

                    var rarity = data.ItemRarity;
                    if (rarity == global::EItemRarity.Common
                        || rarity == global::EItemRarity.Normal
                        || rarity == global::EItemRarity.Rare)
                    {
                        toSell.Add(item);
                        int price = data.SellPrice;
                        if (price > 0) totalCaps += price;
                    }
                }

                if (toSell.Count == 0)
                {
                    Notify(MenuPlugin.IsTurkish
                        ? "Envanterde satilacak Common/Rare silah veya kiyafet bulunamadi."
                        : "No Common/Rare weapons or outfits found to sell.");
                    return;
                }

                for (int i = 0; i < toSell.Count; i++)
                {
                    try { inv.RemoveItem(toSell[i]); } catch { }
                }

                if (totalCaps > 0 && vault.Storage != null)
                {
                    try
                    {
                        vault.Storage.AddResource(new global::GameResources(global::EResource.Nuka, totalCaps));
                    }
                    catch { }
                }

                try { global::SerializeHelper.Save(false, true); } catch { }

                Notify(MenuPlugin.IsTurkish
                    ? toSell.Count + " adet Common/Rare esya satildi (+" + totalCaps + " Caps)!"
                    : "Sold " + toSell.Count + " Common/Rare item(s) for +" + totalCaps + " Caps!");
            }
            catch (Exception ex)
            {
                if (MenuPlugin.Log != null) MenuPlugin.Log.LogWarning("SellCommonRareGear hatasi: " + ex.Message);
            }
        }
    }

    [HarmonyLib.HarmonyPatch]
    internal static class UnlimitedWastelandCarryPatch
    {
        [HarmonyLib.HarmonyPatch(typeof(global::WastelandTeam), "CheckInventoryFull")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_CheckInventoryFull(global::WastelandTeam __instance, ref bool __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandCarryEnabled)
            {
                try
                {
                    if (__instance != null && __instance.TeamEquipment != null && __instance.TeamEquipment.Inventory != null)
                    {
                        var inv = __instance.TeamEquipment.Inventory;
                        if (inv.EmptySpace() < 50)
                        {
                            inv.SetMaxItems(99999);
                        }
                    }
                }
                catch { }
                __result = false;
                return false;
            }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::WastelandTeam), "CheckNukaCapsLimit")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_CheckNukaCapsLimit()
        {
            if (MenuPlugin.IsUnlimitedWastelandCarryEnabled)
            {
                return false;
            }
            return true;
        }

        [HarmonyLib.HarmonyPatch(typeof(global::WastelandParameters), "get_MaxCapsPerMrHandy")]
        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix_MaxCapsPerMrHandy(ref int __result)
        {
            if (MenuPlugin.IsUnlimitedWastelandCarryEnabled)
            {
                __result = 9999999;
                return false;
            }
            return true;
        }
    }

    internal class UnlimitedWastelandCarryCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Sinirsiz Corak Arazi Canta Siniri" : "Unlimited Wasteland Carry Limit"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Corak Arazi (Wasteland) kasiflerinin 100 esya ve Mr. Handy 5000 Caps tasima sinirini kaldirir; cantalari doldu diye zorla geri donmezler."
                    : "Removes the 100-item Wasteland explorer carry limit and 5000-Caps Mr. Handy limit so explorers never get forced to return early.";
            }
        }
        public override string Format { get { return "/unlimitedcarry"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Esyalar" : "Items"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsUnlimitedWastelandCarryEnabled; }
            set { MenuPlugin.IsUnlimitedWastelandCarryEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    internal static class InstantBarberAndCraftController
    {
        private static float _nextCheckTime;

        public static void TickUpdate()
        {
            if (!MenuPlugin.IsInstantBarberAndCraftEnabled) return;
            if (Time.timeScale <= 0f) return;
            float now = Time.unscaledTime;
            if (now < _nextCheckTime) return;
            _nextCheckTime = now + 1.0f;

            if (global::MonoSingleton<global::QuestScene>.IsInstanceValid) return;
            if (!global::MonoSingleton<global::Vault>.IsInstanceValid) return;
            var vault = global::MonoSingleton<global::Vault>.Instance;
            if (vault == null || vault.Rooms == null) return;

            var rooms = vault.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                var room = rooms[i];
                if (room == null) continue;

                var barber = room as global::BarberShopRoom;
                if (barber != null)
                {
                    try
                    {
                        if (barber.IsCustomizationActive())
                        {
                            barber.CompleteCustomizationNow();
                        }
                    }
                    catch { }
                    continue;
                }

                var craft = room as global::CraftingRoom;
                if (craft != null)
                {
                    try
                    {
                        if (craft.HasCraftingItem() && !craft.IsWorkCompleted())
                        {
                            craft.CompleteCraftNow();
                        }
                    }
                    catch { }
                }
            }
        }
    }

    internal class InstantBarberAndCraftCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Aninda Berber & Uretim/Tema" : "Instant Barber & Theme Crafting"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Berberdeki (Barber Shop) gorunum degisimlerini ve Tema/Silah/Kiyafet Atolyesindeki tum uretimleri Quantum harcamadan aninda tamamlar."
                    : "Instantly finishes Barber Shop customizations and all Theme/Weapon/Outfit Workshop crafting without spending Nuka-Cola Quantum.";
            }
        }
        public override string Format { get { return "/instantcraft"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Odalar" : "Rooms"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsInstantBarberAndCraftEnabled; }
            set { MenuPlugin.IsInstantBarberAndCraftEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(global::GameQualityManager), "SetTargetFrameRate")]
    internal static class UnlockFpsPatch
    {
        public static void ApplyNow(bool unlocked)
        {
            try
            {
                if (unlocked)
                {
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = -1;
                }
                else
                {
                    Application.targetFrameRate = 60;
                }
            }
            catch { }
        }

        [HarmonyLib.HarmonyPrefix]
        private static bool Prefix()
        {
            if (MenuPlugin.IsUnlockFpsEnabled)
            {
                ApplyNow(true);
                return false;
            }
            return true;
        }
    }

    internal class UnlockFpsToggleCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "FPS Kilidini Kaldir (60+ FPS)" : "Unlock FPS (60+ FPS)"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "Oyunun 60 FPS sabit sinirini (GameQualityManager.SetTargetFrameRate) ve VSync kilidini kaldirir."
                    : "Overrides the hardcoded 60 FPS cap (GameQualityManager.SetTargetFrameRate) and disables VSync for unlimited FPS.";
            }
        }
        public override string Format { get { return "/unlockfps"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Ayarlar" : "Settings"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsUnlockFpsEnabled; }
            set { MenuPlugin.IsUnlockFpsEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>
    /// 200+ sakinlik buyuk Vault'larda Unity ana is parcacigi yukunu azaltir:
    /// ekran disindaki sakin ve robotlarin Animator + SkinnedMeshRenderer guncellemelerini kapatir
    /// ve SkinWeights/pixelLightCount ayarlarini optimize eder.
    /// </summary>
    internal static class VaultPerformanceBoostController
    {
        private static float _nextPassTime;
        private static bool _savedDefaults;
        private static SkinWeights _origSkinWeights;
        private static int _origPixelLightCount;

        public static void ApplyGlobalQuality(bool enabled)
        {
            try
            {
                if (!_savedDefaults)
                {
                    _origSkinWeights = QualitySettings.skinWeights;
                    _origPixelLightCount = QualitySettings.pixelLightCount;
                    _savedDefaults = true;
                }

                if (enabled)
                {
                    QualitySettings.skinWeights = SkinWeights.TwoBones;
                    QualitySettings.pixelLightCount = 1;
                    _nextPassTime = 0f; // ilk firsatta tum sakinlere uygula
                }
                else
                {
                    QualitySettings.skinWeights = _origSkinWeights;
                    QualitySettings.pixelLightCount = _origPixelLightCount;
                    ApplyToVaultEntities(false);
                }
            }
            catch { }
        }

        public static void TickUpdate()
        {
            if (!MenuPlugin.IsVaultFpsBoostEnabled) return;
            float now = Time.unscaledTime;
            if (now < _nextPassTime) return;
            _nextPassTime = now + 5.0f;

            ApplyToVaultEntities(true);
        }

        private static void ApplyToVaultEntities(bool cullOffscreen)
        {
            try
            {
                if (global::MonoSingleton<global::QuestScene>.IsInstanceValid) return;
                if (!global::MonoSingleton<global::Vault>.IsInstanceValid) return;
                var vault = global::MonoSingleton<global::Vault>.Instance;
                if (vault == null) return;

                var mode = cullOffscreen ? AnimatorCullingMode.CullUpdateTransforms : AnimatorCullingMode.AlwaysAnimate;

                var dwellers = vault.Dwellers;
                if (dwellers != null)
                {
                    for (int i = 0; i < dwellers.Count; i++)
                    {
                        var d = dwellers[i];
                        if (d == null) continue;
                        OptimizeTransform(d.transform, mode, !cullOffscreen);
                    }
                }

                var rooms = vault.Rooms;
                if (rooms != null)
                {
                    for (int r = 0; r < rooms.Count; r++)
                    {
                        var room = rooms[r];
                        if (room == null || room.VaultHelperList == null) continue;
                        var helpers = room.VaultHelperList;
                        for (int h = 0; h < helpers.Count; h++)
                        {
                            var helper = helpers[h];
                            if (helper != null) OptimizeTransform(helper.transform, mode, !cullOffscreen);
                        }
                    }
                }
            }
            catch { }
        }

        private static void OptimizeTransform(Transform tr, AnimatorCullingMode mode, bool updateOffscreen)
        {
            if (tr == null) return;
            var anim = tr.GetComponentInChildren<Animator>();
            if (anim != null && anim.cullingMode != mode)
                anim.cullingMode = mode;

            var smr = tr.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr != null && smr.updateWhenOffscreen != updateOffscreen)
                smr.updateWhenOffscreen = updateOffscreen;
        }
    }

    internal class VaultPerformanceBoostCommand : CustomCommand
    {
        public override string Name
        {
            get { return MenuPlugin.IsTurkish ? "Buyuk Vault FPS Optimizasyonu" : "Large Vault FPS Boost"; }
        }
        public override string Description
        {
            get
            {
                return MenuPlugin.IsTurkish
                    ? "200+ sakinlik kasalarda ekran disindaki sakin ve robotlarin Animator/SkinnedMesh hesaplamalarini durdurup SkinWeights ayarini hafifletir."
                    : "Optimizes large 200+ dweller vaults by culling off-screen Animator and SkinnedMesh updates and lowering SkinWeights overhead.";
            }
        }
        public override string Format { get { return "/fpsboost"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Ayarlar" : "Settings"; } }

        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }

        public override bool IsEnabled
        {
            get { return MenuPlugin.IsVaultFpsBoostEnabled; }
            set { MenuPlugin.IsVaultFpsBoostEnabled = value; }
        }

        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Zaman hizlandirma (10x boost).</summary>
    internal class VatsToggleBoostCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Zaman Hizlandirma (10x Boost)" : "Accelerate Time (10x Boost)"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Oyun ici zamani (uretim, egitim, hamilelik, crafting ve corak topraklar) 10 kat hizlandirir."
            : "Speeds up game time (production, training, crafting, wasteland) by 10x."; } }
        public override string Format { get { return "/vatsboost"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return VatsController.IsBoostEnabled; }
            set { VatsController.IsBoostEnabled = value; }
        }
        public override void Execute(CommandInput message) { }
    }

    /// <summary>Zaman bukme (50x hiper hiz).</summary>
    internal class VatsToggleWarpCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Zaman Bukme (50x Isik Hizi)" : "Time Warp (50x Hyper Speed)"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Oyun ici zamani 50 kat maksimum hiza bukerek saatlik isleri saniyeler icinde bitirir."
            : "Warps game time at 50x speed, completing multi-hour tasks in seconds."; } }
        public override string Format { get { return "/vatswarp"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return VatsController.IsTimeWarpEnabled; }
            set { VatsController.IsTimeWarpEnabled = value; }
        }
        public override void Execute(CommandInput message) { }
    }

    /// <summary>Hiz carpanini ayarla.</summary>
    internal class VatsSetMultiplierCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Hiz Carpani Belirle" : "Set Speed Multiplier"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Zaman hizlandirma carpanini belirler (2x - 100x)."
            : "Sets custom time acceleration multiplier (2x - 100x)."; } }
        public override string Format { get { return "/vatsmult <multiplier>"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            if (message != null && message.Args != null && message.Args.Count > 0)
            {
                string raw = message.Args[0].Replace("x", "").Replace("X", "").Trim();
                float val;
                if (float.TryParse(raw, out val) && val > 0f)
                {
                    VatsController.SpeedMultiplier = Mathf.Clamp(val, 1f, 999f);
                }
            }
        }
    }

    /// <summary>Animasyon hizini ayarla.</summary>
    internal class VatsSetAnimSpeedCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Animasyon Hizini Belirle" : "Set Animation Speed"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Gorsel hareket ve animasyon akicilik hizini ayarlar (1x - 5x)."
            : "Sets visual movement and animation rendering speed (1x - 5x)."; } }
        public override string Format { get { return "/vatsanim <speed>"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            if (message != null && message.Args != null && message.Args.Count > 0)
            {
                string raw = message.Args[0].Replace("x", "").Replace("X", "").Trim();
                float val;
                if (float.TryParse(raw, out val) && val > 0f)
                {
                    VatsController.AnimationSpeed = Mathf.Clamp(val, 1f, 10f);
                }
            }
        }
    }

    /// <summary>Felaketlerde otomatik duraklat.</summary>
    internal class VatsAutoPauseIncidentsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Felaketlerde Duraklat" : "Auto-Pause on Incidents"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Yangin, akrep, olum pencesi veya akinci baskinlarinda zamani otomatik normale dondurur."
            : "Automatically pauses/slows boost during fires, radscorpions, deathclaws, or raiders."; } }
        public override string Format { get { return "/vatspauseincidents"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return VatsController.AutoPauseIncidents; }
            set { VatsController.AutoPauseIncidents = value; }
        }
        public override void Execute(CommandInput message) { }
    }

    /// <summary>Gizemli yabancida duraklat.</summary>
    internal class VatsAutoPauseStrangerCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Gizemli Yabancida Duraklat" : "Auto-Pause on Stranger"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Gizemli Yabanci belirdiginde zamani aninda duraklatir, kapaklari kacirmanizi onler."
            : "Pauses time acceleration when the Mysterious Stranger appears so you can tap him for caps."; } }
        public override string Format { get { return "/vatspausestranger"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return VatsController.AutoPauseStranger; }
            set { VatsController.AutoPauseStranger = value; }
        }
        public override void Execute(CommandInput message) { }
    }

    /// <summary>Ekran bilgi gostergesi (Overlay).</summary>
    internal class VatsToggleOverlayCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Ekran Bilgi Efekti (Overlay)" : "Screen Overlay (V.A.T.S.)"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Hizlandirma etkinken ekran kenarlarindaki CRT tarama cizgilerini ve gecen sure sayacini gosterir/gizler."
            : "Toggles CRT static bands and elapsed time display while time is accelerated."; } }
        public override string Format { get { return "/vatsoverlay"; } }
        public override string Category { get { return "V.A.T.S."; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return VatsController.ShowOverlay; }
            set { VatsController.ShowOverlay = value; }
        }
        public override void Execute(CommandInput message) { }
    }

    // =========================================================================
    // Olay Yoneticisi (Event Manager) Komutlari
    // =========================================================================

    /// <summary>Tum yangin, istila ve saldiran dusmanlari aninda yok eder.</summary>
    internal class EventStopAllCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Tum Olaylari & Baskinlari Bitir" : "Stop All Incidents & Defeat Invaders"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasada devam eden tum yanginlari sondurur, istilalari temizler ve saldiran tum akinci, uzayli ve olum pencelerini aninda yok eder."
            : "Instantly extinguishes all fires, clears infestations, and eliminates all attacking raiders, deathclaws, or aliens."; } }
        public override string Format { get { return "/eventstopall"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.StopAllIncidents();
        }
    }

    /// <summary>Akinci baskini baslat.</summary>
    internal class EventTriggerRaidersCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Akinci Baskini Baslat" : "Trigger Raiders Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen bir Akinci (Raider) saldirisi baslatir."
            : "Immediately launches a Raider attack breaching the Vault door."; } }
        public override string Format { get { return "/eventraiders"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Raiders);
        }
    }

    /// <summary>Olum pencesi baskini baslat.</summary>
    internal class EventTriggerDeathclawsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Olum Pencesi Baskini Baslat" : "Trigger Deathclaws Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen vahsi bir Olum Pencesi (Deathclaw) saldirisi baslatir."
            : "Immediately launches a ferocious Deathclaw assault on the Vault door."; } }
        public override string Format { get { return "/eventdeathclaws"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Deathclaw);
        }
    }

    /// <summary>Uzayli baskini baslat.</summary>
    internal class EventTriggerAliensCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Uzayli Baskini Baslat" : "Trigger Aliens Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen lazerli bir Uzayli (Alien) saldirisi baslatir."
            : "Immediately launches an Alien invader attack on the Vault door."; } }
        public override string Format { get { return "/eventaliens"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Alien);
        }
    }

    /// <summary>Vahsi Ghoul baskini baslat.</summary>
    internal class EventTriggerGhoulsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Vahsi Ghoul Baskini Baslat" : "Trigger Feral Ghouls Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen hizli bir Vahsi Ghoul (Feral Ghoul) saldirisi baslatir."
            : "Immediately launches a Feral Ghoul raid on the Vault door."; } }
        public override string Format { get { return "/eventghouls"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Ghoul);
        }
    }

    /// <summary>Institute Synth baskini baslat.</summary>
    internal class EventTriggerSynthsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Synth Baskini Baslat" : "Trigger Synths Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen bir Institute Synth saldirisi baslatir."
            : "Immediately launches an Institute Synth infiltration attack."; } }
        public override string Format { get { return "/eventsynths"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Gen1Synth);
        }
    }

    /// <summary>Enclave saldirisi baslat.</summary>
    internal class EventTriggerEnclaveCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Enclave Baskini Baslat" : "Trigger Enclave Attack"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasaya hemen bir Enclave Askeri ve Guc Zirhi saldirisi baslatir."
            : "Immediately launches an Enclave Security and Power Armor attack."; } }
        public override string Format { get { return "/eventenclave"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.EnclavePowerArmor);
        }
    }

    /// <summary>Radyasyon akrebi istilasi baslat.</summary>
    internal class EventTriggerRadscorpionsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Radyasyon Akrebi Istilasi" : "Trigger Radscorpions Infestation"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasa odasinda hemen enerji emen bir Radyasyon Akrebi (Radscorpion) istilasi baslatir."
            : "Immediately spawns a burrowing Radscorpion infestation in a vault room."; } }
        public override string Format { get { return "/eventradscorpions"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Radscorpion);
        }
    }

    /// <summary>Kostebek faresi istilasi baslat.</summary>
    internal class EventTriggerMoleratsCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Kostebek Faresi Istilasi" : "Trigger Molerats Infestation"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasa odasinda hemen bir Kostebek Faresi (Molerat) istilasi baslatir."
            : "Immediately spawns a Molerat infestation in a vault room."; } }
        public override string Format { get { return "/eventmolerats"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Molerat);
        }
    }

    /// <summary>Hamambocegi istilasi baslat.</summary>
    internal class EventTriggerRadroachesCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Hamambocegi Istilasi" : "Trigger Radroaches Infestation"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasa odasinda hemen bir Radyasyon Hamambocegi (Radroach) istilasi baslatir."
            : "Immediately spawns a Radroach infestation in a vault room."; } }
        public override string Format { get { return "/eventradroaches"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Radroach);
        }
    }

    /// <summary>Yangin felaketi baslat.</summary>
    internal class EventTriggerFireCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Yangin Baslat" : "Trigger Vault Fire"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasa odasinda hemen bir yangin felaketi baslatir."
            : "Immediately ignites an emergency fire in a vault room."; } }
        public override string Format { get { return "/eventfire"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.TriggerEmergency(ERoomEmergencyMode.Fire);
        }
    }

    /// <summary>Gizemli yabanciyi cagir.</summary>
    internal class EventSpawnStrangerCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Gizemli Yabanciyi Cagir" : "Spawn Mysterious Stranger"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Gizemli Yabanciyi piyano sesiyle birlikte hemen kasada ortaya cikarir, tiklayarak ucretsiz kapak alabilirsiniz."
            : "Immediately spawns the Mysterious Stranger in the vault with piano chime, ready to be tapped for free caps."; } }
        public override string Format { get { return "/eventstranger"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.SpawnMysteriousStranger();
        }
    }

    /// <summary>Sise ve Kapakcigi cagir.</summary>
    internal class EventSpawnBottleAndCappyCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Sise ve Kapakcigi Cagir" : "Call Bottle & Cappy Visit"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Nuka-World maskotlari Bottle & Cappy'yi kasaya nese ve kapak/quantum getirmeleri icin cagirir."
            : "Immediately summons Nuka-World mascots Bottle & Cappy to dance and give caps/quantum."; } }
        public override string Format { get { return "/eventbottleandcappy"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return false; } }
        public override bool HasConfig { get { return false; } }
        public override void Execute(CommandInput message)
        {
            EventManagerController.SpawnBottleAndCappy();
        }
    }

    /// <summary>Felaket ve baskinlari otomatik savustur.</summary>
    internal class EventAutoDefendToggleCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Otomatik Olay Savusturma" : "Auto-Defend Incidents"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Kasada herhangi bir yangin, istila veya baskin basladiginda onu aninda otomatik bitirir."
            : "Automatically and instantly eliminates any fire, infestation, or invader raid the moment it starts."; } }
        public override string Format { get { return "/eventautodefend"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return EventManagerController.AutoDefendEnabled; }
            set { EventManagerController.AutoDefendEnabled = value; }
        }
        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>Gizemli Yabanci ve maskotlari otomatik tikla.</summary>
    internal class EventAutoTapVisitorsToggleCommand : CustomCommand
    {
        public override string Name { get { return MenuPlugin.IsTurkish ? "Ziyaretcileri Otomatik Yakala" : "Auto-Tap Mysterious Stranger"; } }
        public override string Description { get { return MenuPlugin.IsTurkish
            ? "Gizemli Yabanci veya Bottle & Cappy belirdiginde onlari aninda tiklayarak ucretsiz kapak ve odulleri toplar."
            : "Automatically taps Mysterious Stranger and Bottle & Cappy the moment they appear for free caps and rewards."; } }
        public override string Format { get { return "/eventautotap"; } }
        public override string Category { get { return MenuPlugin.IsTurkish ? "Olay Yoneticisi" : "Events"; } }
        public override bool IsToggle { get { return true; } }
        public override bool HasConfig { get { return false; } }
        public override bool IsEnabled
        {
            get { return EventManagerController.AutoTapVisitorsEnabled; }
            set { EventManagerController.AutoTapVisitorsEnabled = value; }
        }
        public override void Execute(CommandInput message)
        {
        }
    }

    /// <summary>
    /// Turkce ve Ingilizce ceviri sozlukleri.
    /// </summary>
    internal static class Localization
    {
        private static readonly Dictionary<string, string> Categories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Dwellers", "Sakinler" },
            { "Rooms", "Odalar" },
            { "Resources", "Kaynaklar" },
            { "Recipes", "Tarifler" },
            { "Items", "Esyalar" },
            { "Pets", "Evcil Hayvanlar" },
            { "Weapons", "Silahlar" },
            { "Saves", "Kayitlar" },
            { "Premium Pass", "Sezon Bileti" },
            { "Settings", "Ayarlar" },
            { "Help", "Yardim" },
            { "FSAutoQuest", "Otomatik Gorev" },
            { "Shop", "Magaza" },
            { "Themes", "Temalar" },
            { "V.A.T.S.", "V.A.T.S. (Zaman)" },
            { "Events", "Olay Yoneticisi" }
        };

        private static readonly Dictionary<string, string> ReverseCategories = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Rooms
            { "Bypass Crafting Level Requirement", "Uretim Seviye Sartini Kaldir" },
            { "Bypass Room Build Requirement", "Oda Insa Nufus Sartini Kaldir" },
            { "Bypass Upgrade Dweller Requirement", "Oda Yukseltme Nufus Sartini Kaldir" },
            { "Bypass Quest Requirements", "Gorev Sartlarini Kaldir" },
            { "Auto Return to Vault", "Otomatik Kasaya Don" },
            { "Instant Return to Vault", "Aninda Kapiya Ulas" },
            // V.A.T.S. (Zaman)
            { "Accelerate Time (10x Boost)", "Zaman Hizlandirma (10x Boost)" },
            { "Time Warp (50x Hyper Speed)", "Zaman Bukme (50x Isik Hizi)" },
            { "Set Speed Multiplier", "Hiz Carpani Belirle" },
            { "Set Animation Speed", "Animasyon Hizini Belirle" },
            { "Auto-Pause on Incidents", "Felaketlerde Duraklat" },
            { "Auto-Pause on Stranger", "Gizemli Yabancida Duraklat" },
            { "Screen Overlay (V.A.T.S.)", "Ekran Bilgi Efekti (Overlay)" },
            { "No Rush Fail", "Hizlandirma Asla Basarisiz Olmasin" },
            { "Override Incident Chance", "Olay Ihtimalini Sabitle" },
            { "Set Incident Chance", "Olay Ihtimali Oranini Belirle" },

            // Event Manager (Olay Yoneticisi)
            { "Stop All Incidents & Defeat Invaders", "Tum Olaylari & Baskinlari Bitir" },
            { "Trigger Raiders Attack", "Akinci Baskini Baslat" },
            { "Trigger Deathclaws Attack", "Olum Pencesi Baskini Baslat" },
            { "Trigger Aliens Attack", "Uzayli Baskini Baslat" },
            { "Trigger Feral Ghouls Attack", "Vahsi Ghoul Baskini Baslat" },
            { "Trigger Synths Attack", "Synth Baskini Baslat" },
            { "Trigger Enclave Attack", "Enclave Baskini Baslat" },
            { "Trigger Radscorpions Infestation", "Radyasyon Akrebi Istilasi" },
            { "Trigger Molerats Infestation", "Kostebek Faresi Istilasi" },
            { "Trigger Radroaches Infestation", "Hamambocegi Istilasi" },
            { "Trigger Vault Fire", "Yangin Baslat" },
            { "Spawn Mysterious Stranger", "Gizemli Yabanciyi Cagir" },
            { "Call Bottle & Cappy Visit", "Sise ve Kapakcigi Cagir" },
            { "Auto-Defend Incidents", "Otomatik Olay Savusturma" },
            { "Auto-Tap Mysterious Stranger", "Ziyaretcileri Otomatik Yakala" },

            // Dwellers
            { "Create Random Custom Dweller", "Rastgele Ozel Sakin Olustur" },
            { "Create Random Dweller", "Rastgele Sakin Olustur" },
            { "Create Random Legendary Dweller", "Rastgele Efsanevi Sakin Olustur" },
            { "Create Random Unique Dweller", "Rastgele Benzersiz Sakin Olustur" },
            { "Finish all Trainings", "Tum Egitimleri Tamamla" },
            { "Instant Adult Cheat", "Aninda Yetiskin Yap" },
            { "Instant Baby Cheat", "Aninda Dogum Yap" },
            { "Max Happy Dwellers", "Tum Sakinleri %100 Mutlu Yap" },
            { "Max Level Dwellers", "Sakinleri Max Seviye Yap" },
            { "Max Special Levels", "Tum SPECIAL Niteliklerini Fulleyin" },
            { "Override Max Dwellers", "Maksimum Sakin Sinirini Kaldir" },
            { "Reset Dweller Levels", "Sakin Seviyelerini 1'e Sifirla" },

            // Resources
            { "Max Resources", "Maksimum Kaynaklar (Sonsuz)" },
            { "Set Resources", "Kaynak Miktarini Belirle" },
            { "Override Storage Limit Cheat", "Depolama Sinirini Kaldir" },
            { "Set Storage Limit", "Depolama Sinirini Belirle" },
            { "Set Nuka Caps", "Nuka Kapak (Caps) Ekle" },
            { "Set Nuka Quantum", "Nuka Quantum Ekle" },
            { "Set Lunchboxes", "Lunchbox (Kutu) Ekle" },
            { "Set MrHandy Boxes", "Mr. Handy Kutusu Ekle" },
            { "Set PetBoxes", "Evcil Hayvan Kutusu Ekle" },
            { "Set Starter Pack Boxes", "Baslangic Paketi Kutusu Ekle" },
            { "Set Stimpacks and Radaways", "Stimpack ve Radaway Ekle" },
            { "Set Curie Boxes", "Curie Kutusu Ekle" },
            { "Set Victor Boxes", "Victor Kutusu Ekle" },
            { "Set Predefined Pack Boxes", "Ozel Paket Kutulari Ekle" },
            { "Set Spin Resources (Pokerchip etc.)", "Sezon Cark Kaynagi (Poker Fisi) Ekle" },
            { "Set Ultracite", "Ultracite Miktari Belirle" },
            { "Set Nuka Quantum Boxes", "Nuka Quantum Kutusu Ekle" },

            // Recipes
            { "Free Crafting", "Ucretsiz Uretim (Malzemesiz)" },
            { "Infinite Crafting Nuka", "Sonsuz Uretim Nukasi" },
            { "Unlock All Recipes Cheat", "Tum Uretim Tariflerini Ac" },

            // Items
            { "Full Scrap Return", "Tam Hurda Iadesi" },
            { "Override Item Limit Cheat", "Esya Envanter Sinirini Kaldir" },
            { "Set Item Limit", "Esya Envanter Sinirini Belirle" },

            // Pets
            { "Overpowered Pets", "Asiri Guclu Evcil Hayvanlar (x1000)" },
            { "Override Pet Limit Cheat", "Evcil Hayvan Sinirini Kaldir" },

            // Weapons
            { "Override Weapon DMG", "Tum Silah Hasarlarini 100 Yap" },

            // Saves
            { "Decrypt Game Saves", "Kayit Dosyasinin Sifresini Coz (.json)" },
            { "Encrypt Game Saves", "Kayit Dosyasini Geri Sifrele" },

            // Premium Pass
            { "Override Premium Plus Pass", "Premium Plus Sezon Biletini Ac" },

            // Settings
            { "Toggle Log Window", "Log Penceresini Ac/Kapat" },
            { "Toggle Menu Button", "Sol Menu Dugmesini Ac/Kapat" },
            { "Toggle Keybind Text", "Kisayol Tus Metnini Ac/Kapat" },
            { "ToggleButtonKeybindText", "Buton Kisayol Metnini Ac/Kapat" },
            { "BindKeyForCommand", "Komuta Kisayol Tusu Ata" },
            { "ListCommands", "Tum Komutlari Listele" },
            { "SetCommandWindow", "Komut Satirini Ac/Kapat" },
            { "SetPersistance", "Ayarlarin Kaliciligini Ac/Kapat" }
        };

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Bypass Crafting Level Requirement", "Oda seviyesi yetmese bile Rare ve Efsanevi esyalari uretmenizi saglar." },
            { "Bypass Room Build Requirement", "Odalari acmak icin gereken sakin sayisi sartini kaldirir." },
            { "Bypass Upgrade Dweller Requirement", "Oda seviyesini yukseltmek icin gereken sakin sayisi sinirini kaldirir." },
            { "Bypass Quest Requirements", "Seviye, silah, kiyafet ve SPECIAL sartlari olmadan tum gorevleri baslatmanizi saglar." },
            { "Auto Return to Vault", "Gorev bittiginde onay beklemeden kasaya doner. Kapaliysa 'Return to Vault' butonunu tiklamanizi bekler." },
            { "Instant Return to Vault", "Gorev bittiginde saatlerce yurume suresini beklemeden ekibi aninda siginak kapisina ulastirir." },
            // V.A.T.S. (Zaman)
            { "Accelerate Time (10x Boost)", "Oyun ici zamani (uretim, egitim, hamilelik, crafting ve corak topraklar) 10 kat hizlandirir." },
            { "Time Warp (50x Hyper Speed)", "Oyun ici zamani 50 kat maksimum hiza bukerek saatlik isleri saniyeler icinde bitirir." },
            { "Set Speed Multiplier", "Zaman hizlandirma carpanini belirler (2x - 100x)." },
            { "Set Animation Speed", "Gorsel hareket ve animasyon akicilik hizini ayarlar (1x - 5x)." },
            { "Auto-Pause on Incidents", "Yangin, akrep, olum pencesi veya akinci baskinlarinda zamani otomatik normale dondurur." },
            { "Auto-Pause on Stranger", "Gizemli Yabanci belirdiginde zamani aninda duraklatir, kapaklari kacirmanizi onler." },
            { "Screen Overlay (V.A.T.S.)", "Hizlandirma etkinken ekran kenarlarindaki CRT tarama cizgilerini ve gecen sure sayacini gosterir/gizler." },
            { "No Rush Fail", "Oda hizlandirmalarinda (Rush) yangin, akrep veya felaket cikmasini engeller." },
            { "Override Incident Chance", "Rastgele olaylarin (yangin, baskin vb.) cikma ihtimalini sabitler." },
            { "Set Incident Chance", "Olay ihtimali yuzdesini (0-100) ayarlar (/overrideincidentchance ile kullanilir)." },
            { "Create Random Custom Dweller", "Siginak kapisi onunde rastgele ozel bir sakin olusturur." },
            { "Create Random Dweller", "Siginak kapisi onunde rastgele bir sakin olusturur." },
            { "Create Random Legendary Dweller", "Siginak kapisi onunde rastgele Efsanevi (Legendary) bir sakin olusturur." },
            { "Create Random Unique Dweller", "Siginak kapisi onunde rastgele Benzersiz (Unique) bir sakin olusturur." },
            { "Finish all Trainings", "Tum sakinlerin devam eden spor/egitim salonu calismalarini aninda bitirir." },
            { "Instant Adult Cheat", "Cocuk sakinlerin aninda yetiskine donusmesini saglar." },
            { "Instant Baby Cheat", "Hamile sakinlerin aninda bebek dogurmasini saglar." },
            { "Max Happy Dwellers", "Siginaktaki tum sakinlerin mutluluk seviyesini %100 yapar." },
            { "Max Level Dwellers", "Tum sakinleri guvenli sekilde maksimum (50) seviyeye cikarir." },
            { "Max Special Levels", "Tum sakinlerin S.P.E.C.I.A.L. istatistiklerini maksimum 10 yapar." },
            { "Override Max Dwellers", "Siginaktaki 200 sakin sinirini asmayi saglar." },
            { "Reset Dweller Levels", "Tum sakinlerin seviyesini 1 yapar (Maksimum can antrenmani icin)." },
            { "Max Resources", "Elektrik, su ve gida kaynaklarini surekli maksimumda tutar." },
            { "Set Resources", "Elektrik, su ve gida miktarini istediginiz degere ayarlar." },
            { "Override Storage Limit Cheat", "Kaynaklar icin depolama sinirini kaldirir." },
            { "Set Storage Limit", "Depolama kapasite sinirini belirlenen degere ayarlar." },
            { "Set Nuka Caps", "Kapak miktarini belirlenen sayiya ayarlar." },
            { "Set Nuka Quantum", "Nuka-Cola Quantum miktarini belirlenen sayiya ayarlar." },
            { "Set Lunchboxes", "Istediginiz sayida Lunchbox verir." },
            { "Set MrHandy Boxes", "Istediginiz sayida Mr. Handy robot kutusu verir." },
            { "Set PetBoxes", "Istediginiz sayida Evcil Hayvan kutusu verir." },
            { "Set Starter Pack Boxes", "Istediginiz sayida Baslangic Paketi kutusu verir." },
            { "Set Stimpacks and Radaways", "Stimpack ve Radaway miktarini belirlenen sayiya ayarlar." },
            { "Set Curie Boxes", "Istediginiz sayida Curie kutusu verir." },
            { "Set Victor Boxes", "Istediginiz sayida Victor kutusu verir." },
            { "Set Predefined Pack Boxes", "Istediginiz sayida Ozel Paket kutulari verir." },
            { "Set Spin Resources (Pokerchip etc.)", "Sezonluk cark kaynaklarinin miktarini ayarlar." },
            { "Set Ultracite", "Ultracite kaynagini belirlenen sayiya ayarlar." },
            { "Free Crafting", "Tum uretim gereksinimlerini kaldirir (Malzeme ve Nuka harcamaz)." },
            { "Infinite Crafting Nuka", "Uretim yaparken Nuka harcanmaz (yalnizca hurda malzemeler gerekir)." },
            { "Unlock All Recipes Cheat", "Oyundaki tum silah, kiyafet ve tema uretim tariflerini acar." },
            { "Full Scrap Return", "Esya parcaladiginizda rastgele parca yerine tarifin tum hurda bilesenlerini geri verir." },
            { "Override Item Limit Cheat", "Siginak envanterindeki maksimum esya tasima limitini kaldirir." },
            { "Set Item Limit", "Envanter esya limitini belirlenen degere ayarlar." },
            { "Overpowered Pets", "Evcil hayvan bonus etkilerini 1000 katina cikarir (Hasar, can, hiz vb.)." },
            { "Override Pet Limit Cheat", "Siginaktaki evcil hayvan sinirini kaldirir." },
            { "Override Weapon DMG", "Oyundaki tum silahlarin hasarini 100 olarak ayarlar." },
            { "Decrypt Game Saves", "Oyun kayit dosyalarini sifresiz JSON formatina donusturup kaydeder." },
            { "Encrypt Game Saves", "Duzenlenmis sifresiz kayit dosyasini oyunda calisacak sekilde geri sifreler." },
            { "Override Premium Plus Pass", "Sezonluk Premium Plus biletini ucretsiz olarak aktif eder." },
            { "Toggle Log Window", "Oyun ici log penceresini gosterir veya gizler." },
            { "Toggle Menu Button", "Ekranin solundaki F4 menu acma butonunu gosterir veya gizler." },
            { "Toggle Keybind Text", "Butonlarin yanindaki kisayol tuslarini gosterir veya gizler." },
            { "ToggleButtonKeybindText", "Buton metinlerinde kisayol bilgisini gosterir veya gizler." },
            { "BindKeyForCommand", "Herhangi bir hile butonuna klavyeden kisayol tusu atar." },
            { "ListCommands", "Konsolda kullanilabilecek tum komutlari listeler." },
            { "SetCommandWindow", "Metin tabanli hile komut satirini acar." },
            { "SetPersistance", "Ayarlarin Kaliciligini Ac/Kapat" },

            // Event Manager (Olay Yoneticisi)
            { "Stop All Incidents & Defeat Invaders", "Kasada devam eden tum yanginlari sondurur, istilalari temizler ve saldiran tum akinci, uzayli ve olum pencelerini aninda yok eder." },
            { "Trigger Raiders Attack", "Kasaya hemen bir Akinci (Raider) saldirisi baslatir." },
            { "Trigger Deathclaws Attack", "Kasaya hemen vahsi bir Olum Pencesi (Deathclaw) saldirisi baslatir." },
            { "Trigger Aliens Attack", "Kasaya hemen lazerli bir Uzayli (Alien) saldirisi baslatir." },
            { "Trigger Feral Ghouls Attack", "Kasaya hemen hizli bir Vahsi Ghoul (Feral Ghoul) saldirisi baslatir." },
            { "Trigger Synths Attack", "Kasaya hemen bir Institute Synth saldirisi baslatir." },
            { "Trigger Enclave Attack", "Kasaya hemen bir Enclave Askeri ve Guc Zirhi saldirisi baslatir." },
            { "Trigger Radscorpions Infestation", "Kasa odasinda hemen enerji emen bir Radyasyon Akrebi (Radscorpion) istilasi baslatir." },
            { "Trigger Molerats Infestation", "Kasa odasinda hemen bir Kostebek Faresi (Molerat) istilasi baslatir." },
            { "Trigger Radroaches Infestation", "Kasa odasinda hemen bir Radyasyon Hamambocegi (Radroach) istilasi baslatir." },
            { "Trigger Vault Fire", "Kasa odasinda hemen bir yangin felaketi baslatir." },
            { "Spawn Mysterious Stranger", "Gizemli Yabanciyi piyano sesiyle birlikte hemen kasada ortaya cikarir, tiklayarak ucretsiz kapak alabilirsiniz." },
            { "Call Bottle & Cappy Visit", "Nuka-World maskotlari Bottle & Cappy'yi kasaya nese ve kapak/quantum getirmeleri icin cagirir." },
            { "Auto-Defend Incidents", "Kasada herhangi bir yangin, istila veya baskin basladiginda onu aninda otomatik bitirir." },
            { "Auto-Tap Mysterious Stranger", "Gizemli Yabanci veya Bottle & Cappy belirdiginde onlari aninda tiklayarak ucretsiz kapak ve odulleri toplar." }
        };

        static Localization()
        {
            foreach (var kv in Categories)
            {
                ReverseCategories[kv.Value] = kv.Key;
            }
            ReverseCategories["Yardım"] = "Help";
            ReverseCategories["Yardim"] = "Help";
            ReverseCategories["Eşyalar"] = "Items";
            ReverseCategories["Esyalar"] = "Items";
            ReverseCategories["Kayıtlar"] = "Saves";
            ReverseCategories["Kayitlar"] = "Saves";
            ReverseCategories["Otomatik Görev"] = "FSAutoQuest";
            ReverseCategories["Otomatik Gorev"] = "FSAutoQuest";
            ReverseCategories["Temalar"] = "Themes";
            ReverseCategories["Olay Yöneticisi"] = "Events";
            ReverseCategories["Olay Yoneticisi"] = "Events";
        }

        public static string TranslateCategory(string category)
        {
            if (string.IsNullOrEmpty(category)) return category;
            string val;
            if (Categories.TryGetValue(category, out val)) return val;
            return category;
        }

        public static string GetEnglishCategory(string category)
        {
            if (string.IsNullOrEmpty(category)) return category;
            string val;
            if (ReverseCategories.TryGetValue(category, out val)) return val;
            return category;
        }

        public static string TranslateName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            string val;
            if (Names.TryGetValue(name, out val)) return val;
            return name;
        }

        public static string TranslateDescription(string name, string fallback)
        {
            if (string.IsNullOrEmpty(name)) return fallback;
            string val;
            if (Descriptions.TryGetValue(name, out val)) return val;
            return fallback;
        }
    }
}
