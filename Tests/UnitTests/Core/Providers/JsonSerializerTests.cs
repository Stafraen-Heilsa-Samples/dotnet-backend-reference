using Directorate.Health.Audit.Core.Providers;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers;

public class JsonSerializerTests
{
    public enum TestEnum
    {
        Test1,
        Test2,
        Test3,
    }

    public class TestClass1
    {
        public int V1 { get; set; }
        public string V2 { get; set; }
        public double V3 { get; set; }
        public TestEnum VFour { get; set; }
    }

    [Fact]
    public void Serialize_Options_UseCamelCaseAndIgnoreNull()
    {
        // Setup
        var testData = new TestClass1()
                       {
                           V1 = 99,
                           V2 = null,
                           V3 = 55.6600d,
                           VFour = TestEnum.Test2
                       };

        // Test
        var underTest = new JsonSerializer();
        var observed = underTest.Serialize<TestClass1>(testData);

        // Verify
        observed.Should().ContainEquivalentOf("\"vfour\":\"Test2\"");
        observed.Should().ContainEquivalentOf("\"v3\":55.66");
        observed.Should().NotContainEquivalentOf("\"v2\":null");
    }

    [Fact]
    public void Deserialize_Options_IgnorePropertyNameCaseAndUseStringEnumConverters()
    {
        // Setup
        var expectedInput = "{\"V1\": 99,\"v3\": -55.660000,\"vfour\":\"Test3\"}";

        // Test
        var underTest = new JsonSerializer();
        var observed = underTest.Deserialize<TestClass1>(expectedInput);

        // Verify
        observed.V1.Should().Be(99);
        observed.V2.Should().BeNull();
        observed.V3.Should().Be(-55.66);
        observed.VFour.Should().Be(TestEnum.Test3);


    }
}
