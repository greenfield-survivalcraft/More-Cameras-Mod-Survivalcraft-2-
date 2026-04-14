using System;
using System.Collections.Generic;
using Engine;
using HarmonyLib;

namespace Game {
    public class TemplateModLoader : ModLoader {
        public override void __ModInitialize() {
            ModsManager.RegisterHook("GetCameraList", this);
            ModsManager.RegisterHook("ManageCameras", this);

            Harmony harmony = new Harmony("xfdz.CinematicCamerasMod");
            harmony.PatchAll();
        }
        
        public override IEnumerable<KeyValuePair<string, int>> GetCameraList() {
            // 30 cinematic cameras for YouTube content creation
            yield return new KeyValuePair<string, int>("Game.FollowCamera", 10);
            yield return new KeyValuePair<string, int>("Game.CinematicCamera", 11);
            yield return new KeyValuePair<string, int>("Game.OrbitalCamera", 12);
            yield return new KeyValuePair<string, int>("Game.AerialCamera", 13);
            yield return new KeyValuePair<string, int>("Game.TrackingCamera", 14);
            yield return new KeyValuePair<string, int>("Game.DroneCamera", 15);
            yield return new KeyValuePair<string, int>("Game.ActionCamera", 16);
            yield return new KeyValuePair<string, int>("Game.PortraitCamera", 17);
            yield return new KeyValuePair<string, int>("Game.WideAngleCamera", 18);
            yield return new KeyValuePair<string, int>("Game.LowAngleCamera", 19);
            yield return new KeyValuePair<string, int>("Game.HighAngleCamera", 20);
            yield return new KeyValuePair<string, int>("Game.OverTheShoulderCamera", 21);
            yield return new KeyValuePair<string, int>("Game.FirstPersonCamera", 22);
            yield return new KeyValuePair<string, int>("Game.DutchAngleCamera", 23);
            yield return new KeyValuePair<string, int>("Game.POVCamera", 24);
            yield return new KeyValuePair<string, int>("Game.BirdseyeCamera", 25);
            yield return new KeyValuePair<string, int>("Game.WormsEyeCamera", 26);
            yield return new KeyValuePair<string, int>("Game.CraneCamera", 27);
            yield return new KeyValuePair<string, int>("Game.SteadicamCamera", 28);
            yield return new KeyValuePair<string, int>("Game.ZoomCamera", 29);
            yield return new KeyValuePair<string, int>("Game.DollyZoomCamera", 30);
            yield return new KeyValuePair<string, int>("Game.ArcCamera", 31);
            yield return new KeyValuePair<string, int>("Game.SplineCamera", 32);
            yield return new KeyValuePair<string, int>("Game.ReactionCamera", 33);
            yield return new KeyValuePair<string, int>("Game.InsertCamera", 34);
            yield return new KeyValuePair<string, int>("Game.CutAwayCamera", 35);
            yield return new KeyValuePair<string, int>("Game.MasterShotCamera", 36);
            yield return new KeyValuePair<string, int>("Game.TwoShotCamera", 37);
            yield return new KeyValuePair<string, int>("Game.ThreeShotCamera", 38);
            yield return new KeyValuePair<string, int>("Game.ExtremeCloseUpCamera", 39);
            yield return new KeyValuePair<string, int>("Game.MediumShotCamera", 40);
        }
        
        public override void ManageCameras(GameWidget gameWidget) {
            gameWidget.AddCamera(new FollowCamera(gameWidget));
            gameWidget.AddCamera(new CinematicCamera(gameWidget));
            gameWidget.AddCamera(new OrbitalCamera(gameWidget));
            gameWidget.AddCamera(new AerialCamera(gameWidget));
            gameWidget.AddCamera(new TrackingCamera(gameWidget));
            gameWidget.AddCamera(new DroneCamera(gameWidget));
            gameWidget.AddCamera(new ActionCamera(gameWidget));
            gameWidget.AddCamera(new PortraitCamera(gameWidget));
            gameWidget.AddCamera(new WideAngleCamera(gameWidget));
            gameWidget.AddCamera(new LowAngleCamera(gameWidget));
            gameWidget.AddCamera(new HighAngleCamera(gameWidget));
            gameWidget.AddCamera(new OverTheShoulderCamera(gameWidget));
            gameWidget.AddCamera(new FirstPersonCamera(gameWidget));
            gameWidget.AddCamera(new DutchAngleCamera(gameWidget));
            gameWidget.AddCamera(new POVCamera(gameWidget));
            gameWidget.AddCamera(new BirdseyeCamera(gameWidget));
            gameWidget.AddCamera(new WormsEyeCamera(gameWidget));
            gameWidget.AddCamera(new CraneCamera(gameWidget));
            gameWidget.AddCamera(new SteadicamCamera(gameWidget));
            gameWidget.AddCamera(new ZoomCamera(gameWidget));
            gameWidget.AddCamera(new DollyZoomCamera(gameWidget));
            gameWidget.AddCamera(new ArcCamera(gameWidget));
            gameWidget.AddCamera(new SplineCamera(gameWidget));
            gameWidget.AddCamera(new ReactionCamera(gameWidget));
            gameWidget.AddCamera(new InsertCamera(gameWidget));
            gameWidget.AddCamera(new CutAwayCamera(gameWidget));
            gameWidget.AddCamera(new MasterShotCamera(gameWidget));
            gameWidget.AddCamera(new TwoShotCamera(gameWidget));
            gameWidget.AddCamera(new ThreeShotCamera(gameWidget));
            gameWidget.AddCamera(new ExtremeCloseUpCamera(gameWidget));
            gameWidget.AddCamera(new MediumShotCamera(gameWidget));
            Log.Information("Cinematic Cameras Mod: 30 cameras added successfully with flicker fix!");
        }
    }
}