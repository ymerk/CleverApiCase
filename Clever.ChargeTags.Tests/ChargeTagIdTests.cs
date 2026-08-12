using Clever.ChargeTags.Domain;

namespace Clever.ChargeTags.Tests;

public class ChargeTagIdTests
{
    [Fact]
    public void Parse_ValidId_ReturnsIdWithSameValue()
    {
        var id = ChargeTagId.Parse("dk-0123456789-clever");

        Assert.Equal("dk-0123456789-clever", id.Value);
    }

    [Theory]
    [InlineData(null)]                          // null
    [InlineData("")]                            // tom
    [InlineData("    ")]                         // whitespace
    [InlineData("xx-0123456789-clever")]        // forkert prefix
    [InlineData("dk-0123456789-dumb")]          // forkert suffix
    [InlineData("dk-123-clever")]               // for få cifre
    [InlineData("dk-012345678901-clever")]       // for mange cifre
    [InlineData("dk-01234abcde-clever")]        // bogstaver
    public void Parse_InvalidId_ThrowsFormatException(string? input)
    {
        Assert.Throws<FormatException>(() => ChargeTagId.Parse(input));
    }

    [Fact]
    public void Parse_SameStringTwice_ProducesEqualIds()
    {
        var a = ChargeTagId.Parse("dk-0123456789-clever");
        var b = ChargeTagId.Parse("dk-0123456789-clever");

        Assert.Equal(a, b);
        Assert.True(a == b);
    }
}
