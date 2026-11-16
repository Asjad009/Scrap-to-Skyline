using UnityEditor;

namespace Games.ScrapToSkyline.Editor
{
    /// <summary>
    /// Pack models under Assets/ThirdParty are only sources for WorldKitBuilder (which bakes atlas meshes),
    /// so they import without materials, animation, cameras or lights and stay CPU-readable in the Editor.
    /// </summary>
    public sealed class ThirdPartyImportRules : AssetPostprocessor
    {
        private const string Root = "Assets/ThirdParty/";

        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Root)) return;
            var model = (ModelImporter)assetImporter;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            model.animationType = ModelImporterAnimationType.None;
            model.importAnimation = false;
            model.importCameras = false;
            model.importLights = false;
            model.importBlendShapes = false;
            model.importVisibility = false;
            model.isReadable = true;
            model.meshCompression = ModelImporterMeshCompression.Off;
            model.generateSecondaryUV = false;
            model.importNormals = ModelImporterNormals.Import;
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root)) return;
            var texture = (TextureImporter)assetImporter;
            texture.isReadable = true;
            texture.maxTextureSize = 1024;
            texture.mipmapEnabled = false;
        }
    }
}
