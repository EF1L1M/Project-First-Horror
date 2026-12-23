using UnityEngine;

namespace HorrorFramework.Audio
{
    public enum FootstepSurface
    {
        Concrete,
        Wood,
        Metal,
        Water,
        Mud,
        Marble
    }

    /// <summary>
    /// Tag component placed on floors/ramps so player and enemy footsteps trigger surface-accurate SFX.
    /// </summary>
    public class SurfaceMaterialTag : MonoBehaviour
    {
        [SerializeField] private FootstepSurface surfaceType = FootstepSurface.Concrete;
        public FootstepSurface SurfaceType => surfaceType;

        public void Configure(FootstepSurface surface)
        {
            surfaceType = surface;
        }
    }
}
