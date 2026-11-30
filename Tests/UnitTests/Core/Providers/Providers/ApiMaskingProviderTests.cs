using Directorate.Health.Audit.Core.Providers.Providers;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers.Providers;

public class ApiMaskingProviderTests
{
    [Theory]
    [InlineData("AAAA.BBBB.DDDDD.ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf", "AAAA.BBBB.DDDDD")]
    [InlineData("AAAA.BBBB.DDDDD.k", "AAAA.BBBB.DDDDD")]
    [InlineData("sadfsadfsadfsadfsadfasfd.sdfasdfdsafsadfdsafdsf.xadfasdfsadfsadfsadf.2343242343424323432432443", "sadfsadfsadfsadfsadfasfd.sdfasdfdsafsadfdsafdsf.xadfasdfsadfsadfsadf")]
    public void MaskSensitive_Masks_SensitiveSectionsCorrectly(string apikeyValue, string expectedValue)
    {
        var underTest = new ApiMaskingProvider();
        var observed = underTest.MaskSensitive(apikeyValue);
        observed.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData("AAAA.BBBB.DDDDD.")]
    [InlineData("AAAA.BBBB.DDDDD")]
    [InlineData("AAAA..BBBB.ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf")]
    [InlineData("..BBBB.ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf")]
    [InlineData("...ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf")]
    [InlineData("...")]
    [InlineData("AAAA.ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf")]
    [InlineData("ksdjhflsakjdhfdslkfjhsdlkjfhaslkfdjhsldakfjhdsafkjhlsajdhf")]
    [InlineData("")]
    [InlineData(null)]
    public void MaskSensitive_ThrowsError_ForInvalidApikeyValues(string invalidApikeyValue)
    {
        var underTest = new ApiMaskingProvider();

        Action throwsTest = ()=> underTest.MaskSensitive(invalidApikeyValue);
        throwsTest.Should().Throw<ArgumentException>();
    }
}
