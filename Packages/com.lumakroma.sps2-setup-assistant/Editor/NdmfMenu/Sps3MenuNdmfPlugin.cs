using System;
using System.Linq;
using LumaKroma.Sps2SetupAssistant.Editor;
using LumaKroma.Sps2SetupAssistant.Editor.Generation;
using nadena.dev.modular_avatar.core;
using nadena.dev.ndmf;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;

[assembly: ExportsPlugin(typeof(LumaKroma.Sps2SetupAssistant.NdmfMenu.Sps3MenuNdmfPlugin))]
namespace LumaKroma.Sps2SetupAssistant.NdmfMenu
{
    public sealed class Sps3MenuNdmfPlugin : Plugin<Sps3MenuNdmfPlugin>
    {
        public override string QualifiedName => "com.lumakroma.sps-setup.menu-layout";
        protected override void Configure()
        {
            InPhase(BuildPhase.Resolving).Run("Place SPS for NDMF menu", context =>
            {
                var avatar = context.AvatarRootObject.GetComponent<VRCAvatarDescriptor>();
                if (avatar == null) return;
                var parentPath = SpsMenuDestination.ParentOf(Sps2SetupStorage.NativeMenuDestination(avatar));
                if (string.IsNullOrEmpty(parentPath)) return;
                // Use the same user-facing component as the upstream Create SPS Menus action.
                var type = TypeCache.GetTypesWithAttribute<AddComponentMenu>().SingleOrDefault(t =>
                    UnityEditor.PackageManager.PackageInfo.FindForAssembly(t.Assembly)?.name == "net.nrzk.spsndmf" &&
                    t.GetCustomAttributes(typeof(AddComponentMenu), false).Cast<AddComponentMenu>()
                        .Any(a => a.componentMenu == "SPSNDMF/SPS Menus (SPSNDMF)"));
                if (type == null) throw new InvalidOperationException("SPS Menus is unavailable. Clear the destination or install a compatible SPS for NDMF.");
                if (avatar.GetComponentInChildren(type, true) != null)
                {
                    Debug.LogWarning("[SPS Setup] Existing SPS Menus controls placement. The Setup destination was skipped.", avatar);
                    return;
                }
                var parent = SpsMenuDestination.InstallationParent(avatar, parentPath);
                var menu = new GameObject("SPS");
                menu.transform.SetParent(parent is Transform transform ? transform : avatar.transform, false);
                menu.AddComponent(type);
                if (parent is VRCExpressionsMenu asset)
                    menu.AddComponent<ModularAvatarMenuInstaller>().installTargetMenu = asset;
            });
        }
    }
}
