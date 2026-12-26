// Helper plugin of Project_66 (Project_66_mk.2 / Project_66_mk.1). It only touches aircraft whose jsonKey is ours, and does six things:
// 1. the stinger: the abdomen swings out when its gun is the chosen weapon, the wheels are up and there is room under it. It folds back when another weapon is chosen, and before she lands.
//    The swing itself is the game's own part for folding wings (FoldingWing, stock on a drone); this file only tells it which way.
//    While it isn't fully out, the gun lies straight and its safety is on. The game's own stowing (Turret.StowForward) can't do that for us:
//    it only knows turrets that stand upright, and would turn a rolling one (AlignmentType.forward) sideways. So this file straightens the gun itself.
// 2. the balance: the game moves the balance of the main hull to the middle of its collision shape; this puts ours back.
// 3. weapons of other packs: where one is installed, those of its weapons that we have measured on our pylons are offered there (aircraft/weapons/guests.py).
//    Kuznia Arsenal, agreed with its author HoneySelect on 26 December 2026: only names here, nothing of theirs is in our mod.
// 4. the calibre: the gun in the stinger is part of the hull and set up as 57 mm. If the 76 mm is on the load list, its settings are copied over from a switched-off twin (gun76) before the game makes its weapon slots.
// 5. the mount under the chin: laser and 20 mm each aim for themselves (the game's turrets, invisible); this turns the ball one sees to the one that has the word: the laser as soon as a missile flies at her,
//    else the one in the pilot's hand, else the gun with its own target. The gun is silent while the ball looks elsewhere. The laser hears of every missile that flies at her within 6 km and in sight, four times a second: the white eye sees those, too, that set off no warning.
// 6. the weapon screen in the cockpit shows her own front view and our names for the pylons.
// Without this file the aircraft still flies: the abdomen stays folded, the gun looks backwards.
// Written against game 0.35.4 and flown there. Not tried in multiplayer.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("project66.rules", "Project_66 Rules", "0.0.8")]
public class Project66Rules : BaseUnityPlugin
{
    public const string KeyMk2 = "Project_66_mk.2";   // jsonKey of Project_66_mk.2
    public const string KeyMk1 = "Project_66_mk.1";   // jsonKey of Project_66_mk.1

    // metres of air under the wheels. The muzzle reaches 4.6 m below them on its way, and folding takes 2.8 s
    const float OutAbove = 9f, InBelow = 7f;
    const float SwingsPerSecond = 36f / 110f;          // SWING_RATE / SWING in aircraft/flight/flight_numbers.py

    const float KeepOut = 1.2f;                        // seconds it stays out after another weapon was chosen: stepping through the weapons doesn't make it flap
    const float RollBack = 90f, BendBack = 60f;        // degrees a second, as the turret itself

    class State { public bool Out; public float Chosen = -99f; public Gunner[] Guns; public bool Told, Looked; public Transform RamA, RamB; public Transform Yaw, Pitch, Spin, Barrel; public Turret Laser, Gun; public Gun Small; public float Fed, Sought = -9f, Y, P; }
    class Gunner { public Turret T; public Transform Bend; public bool Stowed; public float Roll, Angle; }     // angles still to be taken back
    static readonly AccessTools.FieldRef<Turret, float> rollOf = AccessTools.FieldRefAccess<Turret, float>("traverseAngle"), bendOf = AccessTools.FieldRefAccess<Turret, float>("elevationAngle");
    static readonly AccessTools.FieldRef<Turret, Transform> jointOf = AccessTools.FieldRefAccess<Turret, Transform>("elevationTransform");
    static readonly ConditionalWeakTable<Aircraft, State> states = new ConditionalWeakTable<Aircraft, State>();
    static BepInEx.Logging.ManualLogSource log;

    void Awake()
    {
        log = Logger; var h = new Harmony("project66.rules");
        Do(h, typeof(FoldingWing), "FixedUpdate", nameof(Swing), null);
        Do(h, typeof(Aircraft), "SetComplexPhysics", null, nameof(Balance));
        Do(h, typeof(Hardpoint), "SpawnMount", nameof(Calibre), null);
        Do(h, typeof(Gun), "Fire", nameof(MayFire), null);
        Do(h, typeof(TacScreen), "Initialize", null, nameof(Screens));
        guests = Config.Bind("Weapons of other packs", "Enabled", true, "Offer weapons of other installed packs on Project_66. In multiplayer everybody needs the same setting.");
        // packs come in at different moments: look again whenever a scene is loaded, always before anybody can choose weapons
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (s, m) => { try { if (guests.Value) Offer(); } catch (Exception e) { log.LogWarning("weapons of other packs: " + e.Message); } };
    }

    // ---- 57 or 76 mm
    const string Big = "P66_sting76_80", Twin = "gun76";
    static readonly string[] Settings = { "guidedProjectile", "fireSounds", "fireStart", "tracerColor", "tracerSize", "tracerRatio", "bulletSelfDestruct", "bulletSpread", "proximityTimer", "impactEffectGround", "impactEffectConcrete", "impactEffectArmor", "impactEffectWater", "selfDestructEffect", "fireRate", "magazineCapacity", "volume", "pitch", "pitchVariation", "recoilImpulse", "recoilTravel", "recoilRate", "recoilReturnRate" };
    class Bore { public object[] Own; public bool Big; }
    static readonly ConditionalWeakTable<Gun, Bore> bores = new ConditionalWeakTable<Gun, Bore>();
    static System.Reflection.FieldInfo Field(string n) => AccessTools.Field(typeof(Gun), n);

    // runs before the game hangs a load on one place. It must come first: the game makes the turret's weapon slot from the gun's data sheet before it looks at the load,
    // so a gun that is still 57 mm at that moment gets a slot of its own beside the 76 mm (seen in flight, 26 December)
    static void Calibre(Hardpoint __instance, Aircraft aircraft, NuclearOption.SavedMission.Loadout.Mount mount)
    {
        try
        {
            var m = mount.WeaponMount; if (m == null || m.info == null || !Ours(aircraft) || __instance.BuiltInWeapons == null) return;
            foreach (var w in __instance.BuiltInWeapons)
            {
                var gun = w as Gun; if (gun == null) continue; var node = gun.transform.Find(Twin); var twin = node == null ? null : node.GetComponent<Gun>(); if (twin == null) continue;
                var b = bores.GetOrCreateValue(gun); if (b.Own == null) b.Own = Settings.Select(n => Field(n).GetValue(gun)).ToArray();
                bool big = m.jsonKey == Big; if (big != b.Big) log.LogInfo("the stinger now carries " + m.mountName); b.Big = big; gun.info = m.info;
                for (int i = 0; i < Settings.Length; i++) Field(Settings[i]).SetValue(gun, big ? Field(Settings[i]).GetValue(twin) : b.Own[i]);
                Field("fireInterval").SetValue(gun, 60f / (float)Field("fireRate").GetValue(gun)); Field("muzzleVelocity").SetValue(gun, m.info.muzzleVelocity);
                AccessTools.Property(typeof(Gun), "ImpactEffectsPrefabs").SetValue(gun, new[] { "impactEffectGround", "impactEffectConcrete", "impactEffectArmor", "impactEffectWater", "selfDestructEffect" }.Select(n => (GameObject)Field(n).GetValue(gun)).ToArray(), null);
                foreach (var t in gun.GetComponentsInChildren<Transform>(true)) { if (t.name == "m_barrel") t.gameObject.SetActive(!big); else if (t.name == "m_barrel76") t.gameObject.SetActive(big); }
            }
            // the turret noted the data sheet when it was made
            if (__instance.BuiltInTurrets != null) foreach (var t in __instance.BuiltInTurrets) if (t != null && t.GetWeaponStations() != null) foreach (var st in t.GetWeaponStations()) if (st != null) st.WeaponInfo = m.info;
        }
        catch (Exception e) { log.LogWarning("calibre: " + e.Message); }
    }

    // set of pylons = weapons that fit there, measured with wheels down, on their way and up, gun pod folded and out
    static readonly string[] Fits =
    {
        "Inner Pylons=KZ_HR80_x20 KZ_HR122_x5 KZ_HR340_x1 KZ_AG29_x1 KZ_AG88_x1 KZ_AR25_x1 KZ_AS35_x1 KZ_AA73_x1 KZ_AA73R_x1 KZ_AA9_x4 KZ_GB500_x1 KZ_BB500_x1 KZ_CD30 KZ_GP23_pod KZ_TR90 KZ_RB8 KZ_DK5_x1",
        "Outer Pylons=KZ_HR80_x20 KZ_HR122_x5 KZ_HR340_x1 KZ_AG29_x1 KZ_AG88_x1 KZ_AR25_x1 KZ_AS35_x1 KZ_AA73_x1 KZ_AA73R_x1 KZ_AA9_x4 KZ_GB500_x1 KZ_BB500_x1 KZ_CD30 KZ_GP23_pod KZ_TR90 KZ_RB8 KZ_DK5_x1",
        "Left Wingtip=KZ_AA73_x1",
        "Right Wingtip=KZ_AA73_x1",
    };
    static BepInEx.Configuration.ConfigEntry<bool> guests;

    static void Offer()
    {
        var all = Encyclopedia.WeaponLookup; if (all == null || Encyclopedia.i == null || Encyclopedia.i.aircraft == null) return;
        foreach (var d in Encyclopedia.i.aircraft)
        {
            if (d == null || d.unitPrefab == null || (d.jsonKey != KeyMk2 && d.jsonKey != KeyMk1)) continue;
            var wm = d.unitPrefab.GetComponentInChildren<WeaponManager>(true); if (wm == null || wm.hardpointSets == null) continue; int n = 0;
            foreach (var line in Fits)
            {
                int eq = line.IndexOf('='); var set = Array.Find(wm.hardpointSets, q => q != null && q.name == line.Substring(0, eq)); if (set == null) continue; if (set.weaponOptions == null) set.weaponOptions = new List<WeaponMount>();
                foreach (var key in line.Substring(eq + 1).Split(' ')) { WeaponMount m; if (all.TryGetValue(key, out m) && m != null && !set.weaponOptions.Contains(m)) { set.weaponOptions.Add(m); n++; } }
            }
            if (n > 0) log.LogInfo("weapons of other packs on " + d.jsonKey + ": " + n + " places");
        }
    }

    static void Do(Harmony h, Type t, string m, string pre, string post)
    {
        try
        {
            var g = AccessTools.DeclaredMethod(t, m); if (g == null) { log.LogWarning("the game has changed: no " + t.Name + "." + m); return; }
            h.Patch(g, pre == null ? null : new HarmonyMethod(typeof(Project66Rules), pre), post == null ? null : new HarmonyMethod(typeof(Project66Rules), post));
            log.LogInfo("active: " + t.Name + "." + m);
        }
        catch (Exception e) { log.LogWarning(t.Name + "." + m + " not active: " + e.Message); }
    }

    static bool Ours(Aircraft a) => a != null && a.definition != null && (a.definition.jsonKey == KeyMk2 || a.definition.jsonKey == KeyMk1);

    // where the abdomen should be. Two heights, so that it doesn't flap when she flies along the edge
    public static bool WantOut(bool was, bool wheelsUp, float air) => wheelsUp && air > (was ? InBelow : OutAbove);

    // runs before each step of the folding part, on every computer: wheels and height are known everywhere, so all see the same
    static void Swing(Aircraft ___aircraft, ref float ___rotationSpeed, float ___progress)
    {
        var a = ___aircraft; if (!Ours(a)) return;
        var s = states.GetOrCreateValue(a);
        if (s.Guns == null) s.Guns = Find(a);
        if (Chosen(a, s.Guns)) s.Chosen = Time.timeSinceLevelLoad;
        s.Out = Time.timeSinceLevelLoad - s.Chosen < KeepOut && WantOut(s.Out, a.gearState == LandingGear.GearState.LockedRetracted, a.radarAlt);
        ___rotationSpeed = s.Out ? SwingsPerSecond : -SwingsPerSecond;
        Rams(a, s); Chin(a, s); bool stowed = !s.Out || ___progress < .98f;
        foreach (var g in s.Guns) if (g.T != null) Stow(g, stowed, Time.fixedDeltaTime);
    }

    // the two halves of the swing rams: the cylinder sits on the hull, the rod on the neck, each looks at the other's pin
    static void Rams(Aircraft a, State s)
    {
        if (!s.Looked) { s.Looked = true; foreach (var p in a.partLookup) if (p != null) foreach (var t in p.GetComponentsInChildren<Transform>(true)) { if (t.name == "ramA") s.RamA = t; else if (t.name == "ramB") s.RamB = t; } }
        if (s.RamA == null || s.RamB == null) return; var d = s.RamB.position - s.RamA.position; if (d.sqrMagnitude < .01f || d.sqrMagnitude > 4f) return;      // over 2 m: shot off
        var x = a.transform.right; s.RamA.rotation = Quaternion.LookRotation(d, Vector3.Cross(d, x)); s.RamB.rotation = Quaternion.LookRotation(-d, Vector3.Cross(-d, x));
    }

    // is the stinger the weapon in hand? The game tells every computer which station a pilot has chosen, so all see the same
    static bool Chosen(Aircraft a, Gunner[] guns)
    {
        var w = a.weaponManager; var st = w == null ? null : w.currentWeaponStation; if (st == null || st.Turrets == null) return false;
        foreach (var g in guns) if (g.T != null && st.Turrets.Contains(g.T)) return true;
        return false;
    }

    // ---- the screen that shows which weapon hangs where: her own front view instead of the Chicane's, and our names for the pylons
    static void Screens(TacScreen __instance, Aircraft aircraft)
    {
        try
        {
            if (!Ours(aircraft)) return; Transform own = null; foreach (var p in aircraft.partLookup) if (p != null) foreach (var t in p.GetComponentsInChildren<Transform>(true)) if (t.name == "p66_front") own = t; if (own == null) return;
            foreach (var t in __instance.GetComponentsInChildren<RectTransform>(true)) { if (t.name == "frontProfile") t.GetComponent<UnityEngine.UI.Image>().sprite = own.GetComponent<UnityEngine.UI.Image>().sprite; var at = own.Find("p66_" + t.name); if (at != null) t.anchoredPosition = at.localPosition; }
            foreach (var t in __instance.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)) switch (t.text) { case "R.BAY": t.text = "R.INNER"; break; case "L.BAY": t.text = "L.INNER"; break; case "R.PYLON": t.text = "R.OUTER"; break; case "L.PYLON": t.text = "L.OUTER"; break; }
        }
        catch (Exception e) { log.LogWarning("front view: " + e.Message); }
    }

    // ---- the mount under the chin
    static readonly AccessTools.FieldRef<Turret, Transform> looks = AccessTools.FieldRefAccess<Turret, Transform>("elevationTransform");
    static readonly System.Reflection.MethodInfo heard = AccessTools.Method(typeof(Turret), "Turret_OnDetectTarget"), scanned = AccessTools.Method(typeof(Turret), "Turret_OnCompleteScan");
    static readonly HashSet<Gun> silent = new HashSet<Gun>();
    const float BallRate = 220f, Beside = 3f, LaserHears = 6000f;      // degrees a second; degrees the ball may be off before the gun is silent; metres
    static bool MayFire(Gun __instance) => silent.Count == 0 || !silent.Contains(__instance);

    static void Chin(Aircraft a, State s)
    {
        if (s.Yaw == null || ((s.Laser == null || s.Gun == null) && Time.timeSinceLevelLoad - s.Sought > 1f))
        {
            s.Sought = Time.timeSinceLevelLoad;
            foreach (var p in a.partLookup) if (p != null) foreach (var t in p.GetComponentsInChildren<Transform>(true)) switch (t.name) { case "chinYaw": s.Yaw = t; break; case "chinPitch": s.Pitch = t; break; case "chinSpin": s.Spin = t; break; case "chinG_barrel": s.Barrel = t; break; case "chinL": s.Laser = t.GetComponent<Turret>(); break; case "chinG": s.Gun = t.GetComponent<Turret>(); s.Small = t.GetComponentInChildren<Gun>(true); break; }
        }
        if (s.Yaw == null || s.Pitch == null) return;
        var st = a.weaponManager == null ? null : a.weaponManager.currentWeaponStation; Func<Turret, bool> inHand = t => t != null && st != null && st.Turrets != null && st.Turrets.Contains(t);
        // the laser is told of every missile that has her as its target and is in sight. Its own turret then chooses
        if (s.Laser != null && (a.IsServer || GameManager.IsLocalAircraft(a)) && Time.timeSinceLevelLoad - s.Fed > .25f)
        {
            s.Fed = Time.timeSinceLevelLoad; int n = 0;
            foreach (var u in UnitRegistry.allUnits)
            {
                var m = u as Missile; if (m == null || m.disabled || m.targetID != a.persistentID || a.NetworkHQ == null || m.NetworkHQ == a.NetworkHQ || (m.transform.position - a.transform.position).sqrMagnitude > LaserHears * LaserHears || !m.LineOfSight(a.transform.position, 1000f)) continue;
                if (a.NetworkHQ.GetTrackingData(m.persistentID) == null) a.NetworkHQ.CmdUpdateTrackingInfo(m.persistentID); heard.Invoke(s.Laser, new object[] { m }); n++;
            }
            if (n > 0) scanned.Invoke(s.Laser, null);
        }
        bool threat = s.Laser != null && s.Laser.GetTarget() is Missile, down = a.gearState != LandingGear.GearState.LockedRetracted;
        var lead = down ? null : threat ? s.Laser : inHand(s.Laser) ? s.Laser : inHand(s.Gun) || (s.Gun != null && s.Gun.GetTarget() != null) ? s.Gun : null;
        var dir = lead != null ? looks(lead).forward : s.Yaw.parent.forward; var d = s.Yaw.parent.InverseTransformDirection(dir); float step = BallRate * Time.fixedDeltaTime;
        s.Y = Mathf.MoveTowards(s.Y, Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -100f, 100f), step); s.P = Mathf.MoveTowards(s.P, Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg, -12f, 55f), step);
        s.Yaw.localRotation = Quaternion.Euler(0f, s.Y, 0f); s.Pitch.localRotation = Quaternion.Euler(s.P, 0f, 0f); if (s.Spin != null && s.Barrel != null) s.Spin.localRotation = Quaternion.Euler(0f, 0f, s.Barrel.localEulerAngles.z);
        if (s.Small != null) { if (lead == s.Gun && Vector3.Angle(s.Pitch.forward, dir) < Beside) silent.Remove(s.Small); else silent.Add(s.Small); }
    }

    static void Stow(Gunner g, bool stowed, float dt)
    {
        var t = g.T;
        if (stowed && !g.Stowed)
        {
            g.Roll = Mathf.DeltaAngle(0f, rollOf(t)); g.Angle = bendOf(t);      // the roll adds up without end; back the short way
            rollOf(t) = 0f; bendOf(t) = 0f;                                     // so the game's own stowing finds nothing to do
        }
        if (stowed != g.Stowed) { g.Stowed = stowed; t.SetStowed(stowed); }
        if (!stowed) return;
        g.Roll = Mathf.MoveTowards(g.Roll, 0f, RollBack * dt); g.Angle = Mathf.MoveTowards(g.Angle, 0f, BendBack * dt);
        t.transform.localEulerAngles = new Vector3(0f, 0f, g.Roll); if (g.Bend != null) g.Bend.localEulerAngles = new Vector3(g.Angle, 0f, 0f);
        var w = t.GetWeapon(); if (w != null) w.Safety = true;                  // the turret takes it off again once it's on its mark
    }

    // in full physics the hull parts are no longer children of the aircraft, so ask each part
    static Gunner[] Find(Aircraft a)
    {
        var l = new List<Gunner>(); foreach (var p in a.partLookup) if (p != null) foreach (var t in p.GetComponentsInChildren<Turret>(true)) if (!t.name.StartsWith("chin") && !l.Exists(g => g.T == t)) l.Add(new Gunner { T = t, Bend = jointOf(t) });
        return l.ToArray();
    }

    static void Balance(Aircraft __instance)
    {
        if (!Ours(__instance) || __instance.rb == null) return;
        var p = __instance.GetComponent<UnitPart>(); if (p == null || p.CenterOfMass == null) return;
        var was = __instance.rb.centerOfMass; __instance.rb.centerOfMass = __instance.rb.transform.InverseTransformPoint(p.CenterOfMass.position);
        var s = states.GetOrCreateValue(__instance); if (s.Told) return; s.Told = true; log.LogInfo("hull balance " + was + " -> " + __instance.rb.centerOfMass);
    }
}
