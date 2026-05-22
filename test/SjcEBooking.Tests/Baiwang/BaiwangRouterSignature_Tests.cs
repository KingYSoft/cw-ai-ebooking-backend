using System.Collections.Generic;
using SjcEBooking.Application.Baiwang;
using Xunit;

namespace SjcEBooking.Tests.Baiwang;

public class BaiwangRouterSignature_Tests
{
    [Fact]
    public void ComputeSign_IsDeterministicAndUppercaseHex()
    {
        var parameters = new Dictionary<string, string>
        {
            ["appKey"] = "k",
            ["token"] = "t",
            ["method"] = "m",
            ["version"] = "6.0"
        };

        var sign1 = BaiwangRouterSignature.ComputeSign(parameters, "secret");
        var sign2 = BaiwangRouterSignature.ComputeSign(parameters, "secret");

        Assert.Equal(sign1, sign2);
        Assert.Equal(32, sign1.Length);
        Assert.Equal(sign1, sign1.ToUpperInvariant());
        foreach (var c in sign1)
        {
            Assert.True(c is >= '0' and <= '9' or >= 'A' and <= 'F');
        }
    }
}
