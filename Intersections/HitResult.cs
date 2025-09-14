using Primitives;
using System.Numerics;

namespace Pathtracer;

public struct HitResult(
    bool isHit,
    IPrimitive? primitive,
    float distance1,
    Vector3 hitPoint1,
    Vector3 hitNormal,
    Vector3 hitDirection)
{
    public bool IsHit = isHit;
    public float Distance1 = distance1;
    public float Distance2 = 0; // For sphere intersections
    public Vector3 HitPoint1 = hitPoint1;
    public Vector3 HitPoint2 = Vector3.Zero; // For sphere intersections
    public Vector3 Normal = hitNormal;
    public Vector3 HitDirection = hitDirection;
    public IPrimitive? Primitive = primitive;

    public static HitResult Skybox = new(false, null, float.MaxValue, Vector3.Zero,
        Vector3.Zero, Vector3.Zero);
}