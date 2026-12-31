using EFT.CameraControl;

namespace Smoothie;

// EFT 1.3.5 moved IsAnyOpticCameraRendering off IOpticCameraManager onto its two implementations
// (OpticCameraManager, and OpticCameraManagerRs that the render stack uses).
internal static class Optics
{
    internal static bool Rendering(IOpticCameraManager? optics)
    {
        if (optics is not Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase obj) return false;
        var rs = obj.TryCast<OpticCameraManagerRs>();
        if (rs != null) return rs.IsAnyOpticCameraRendering;
        var plain = obj.TryCast<OpticCameraManager>();
        return plain != null && plain.IsAnyOpticCameraRendering;
    }
}
