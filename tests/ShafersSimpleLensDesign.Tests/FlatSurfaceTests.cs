using ShafersSimpleLensDesign.Core;
using Xunit;

namespace ShafersSimpleLensDesign.Tests;

public class FlatSurfaceTests
{
    // An aplanatic first surface in a parallel beam is flat by the rules, but the rules' Newton iteration leaves it at a
    // curvature like 1e-29. Traced with its radius 1/c, the intersection rounded to the ray's starting point, and the ray
    // was refracted at the entrance pupil, 30 mm in front of the lens here, instead of at the lens.
    [Theory]
    [InlineData(1e-29)]
    [InlineData(-1e-29)]
    [InlineData(1e-20)]
    public void ANearlyFlatSurfaceTracesAsAPlane(double c0)
    {
        double[] n = [1, 1.6, 1], t = [6, 120];
        var plane = SkewTrace.Trace(n, t, [0, -0.012], 8, 0.3, 0.7, -30, 10);
        var flat = SkewTrace.Trace(n, t, [c0, -0.012], 8, 0.3, 0.7, -30, 10);
        Assert.True(plane.Ok && flat.Ok);
        Assert.Equal(plane.X, flat.X, 9);
        Assert.Equal(plane.Y, flat.Y, 9);
        Assert.Equal(plane.M, flat.M, 12);
    }

    [Fact]
    public void TheIntersectionIsTheSphereOneNearerTheVertex()
    {
        // From (0, 5, -10) along the axis to the sphere of radius 50 through the vertex: at z = 50 - sqrt(50^2 - 5^2).
        Assert.True(SkewTrace.Hit(1 / 50.0, 0, 5, -10, 0, 0, 1, out double s));
        Assert.Equal(10 + 50 - Math.Sqrt(2500 - 25), s, 12);
        Assert.True(SkewTrace.Hit(-1 / 50.0, 0, 5, -10, 0, 0, 1, out s));
        Assert.Equal(10 - 50 + Math.Sqrt(2500 - 25), s, 12);
        Assert.False(SkewTrace.Hit(1 / 50.0, 0, 60, -10, 0, 0, 1, out _));
    }
}
