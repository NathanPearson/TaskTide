using FluentAssertions;

public class SmokeTests
{
    [Fact]
    public void True_is_true() => true.Should().BeTrue();
}
