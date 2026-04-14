using System;
using Engine;
using HarmonyLib;
using Game;

namespace Game {
    [HarmonyPatch(typeof(SubsystemSky))]
    public static class CameraFlickerFix {
        
        // Parche para DrawSkydome - mejora el DepthStencilState y añade Distance Culling
        [HarmonyPrefix]
        [HarmonyPatch("DrawSkydome")]
        public static bool DrawSkydome(SubsystemSky __instance, Camera camera) {
            if (SettingsManager.SkyRenderingMode == SkyRenderingMode.Disabled) return true;
            
            // Ajustar DepthStencilState para evitar Z-Fighting en el horizonte
            Display.DepthStencilState = DepthStencilState.DepthRead;
            
            // Forzar sincronización de FarPlane con VisibilityRange
            float visibilityRange = SettingsManager.VisibilityRange;
            if (visibilityRange > 0f) {
                // Ajuste dinámico del far plane para evitar clipping en el horizonte
                camera.FarPlaneDistance = Math.Max(visibilityRange * 1.5f, 1000f);
            }
            
            return true; // Continuar con el Draw original
        }
        
        // Parche para DrawClouds - mejora el blending en el horizonte
        [HarmonyPrefix]
        [HarmonyPatch("DrawClouds")]
        public static bool DrawClouds(SubsystemSky __instance, Camera camera) {
            // Mejorar el blending de las nubes cerca del horizonte
            Display.BlendState = BlendState.AlphaBlend;
            return true;
        }
        
        // Parche para UpdateLightAndViewParameters - sincronizar VisibilityRange
        [HarmonyPostfix]
        [HarmonyPatch("UpdateLightAndViewParameters")]
        public static void UpdateLightAndViewParameters(SubsystemSky __instance) {
            // Forzar actualización de VisibilityRange desde SettingsManager
            float visibilityRange = SettingsManager.VisibilityRange;
            __instance.VisibilityRange = visibilityRange;
            
            // Ajustar la densidad de niebla basada en la distancia
            float fogDensity = __instance.ViewFogDensity;
            if (fogDensity < 0.01f) {
                // Evitar que la niebla desaparezca completamente en el horizonte
                __instance.m_viewFogDensity = Math.Max(fogDensity, 0.005f);
            }
        }
    }
}