using Primitives;
using System.Numerics;

namespace Pathtracer.Primitives;

public class Plane(Vector3 position, Vector3 normal) : IPrimitive
{
    private readonly Vector3 _normal = normal;
    private readonly Vector3 _position = position;

    public HitResult Intersect(Vector3 origin, Vector3 direction)
    {
        var result = HitResult.Skybox;

        var numerator = Vector3.Dot(_position - origin, _normal);
        var denominator = Vector3.Dot(direction, _normal);
        var t = numerator / denominator;
        if (t >= 0)
        {
            result.IsHit = true;
            result.Distance1 = t;
            result.Primitive = this;
            result.HitPoint1 = origin + t * direction;
            result.Normal = _normal;
            result.HitDirection = direction;
        }

        return result;
    }
}