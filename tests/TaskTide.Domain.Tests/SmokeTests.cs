// <copyright file="SmokeTests.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
using FluentAssertions;

public class SmokeTests
{
    [Fact]
    public void True_is_true() => true.Should().BeTrue();
}
