using System.Reflection;

namespace vc.Gamer.Ifx.Tests;

// VT-S-05: the suite-local Ifx holds no business content. A type is added to AllowedPublicTypes only
// after it passes the Governance Ifx scope test (system design 10.5).
public sealed class IfxContentScanTests
{
    private static readonly HashSet<string> AllowedPublicTypes = [];

    private static readonly string[] BusinessWords =
        ["Suit", "Rank", "Color", "Colour", "Card", "Pile", "Board", "Piece", "Rule", "Outcome", "Result", "Game", "Engine", "Session", "Parameter"];

    private static Assembly Ifx => Assembly.Load("vc.Gamer.Ifx");

    [Fact]
    public void Public_surface_is_limited_to_the_approved_types()
    {
        var exported = Ifx.GetExportedTypes().Select(t => t.FullName!).ToHashSet();

        Assert.True(exported.IsSubsetOf(AllowedPublicTypes), $"Unapproved public types: {string.Join(", ", exported.Except(AllowedPublicTypes))}");
    }

    [Fact]
    public void Public_types_carry_no_business_names()
    {
        var offenders = Ifx.GetExportedTypes()
            .Where(t => BusinessWords.Any(w => t.Name.Contains(w, StringComparison.Ordinal)))
            .Select(t => t.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void References_no_other_suite_assembly()
    {
        var suiteReferences = Ifx.GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(n => n.StartsWith("vc.Gamer.", StringComparison.Ordinal));

        Assert.Empty(suiteReferences);
    }
}
