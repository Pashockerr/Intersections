using Pathtracer;
using System.Numerics;

namespace Primitives;

public interface IPrimitive
{
    public HitResult Intersect(Vector3 origin, Vector3 direction);
}