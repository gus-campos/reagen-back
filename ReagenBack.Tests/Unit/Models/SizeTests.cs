using FluentAssertions;
using ReagenBack.Core.Models;
using MeasurementUnit = ReagenBack.Core.Models.Unit;

namespace ReagenBack.Tests.Unit.Models;

public class SizeTests
{
    [Theory]
    [InlineData(MeasurementUnit.Kilogram, Dimension.Mass)]
    [InlineData(MeasurementUnit.Liter, Dimension.Volume)]
    [InlineData(MeasurementUnit.Mol, Dimension.Matter)]
    [InlineData(MeasurementUnit.Units, Dimension.Count)]
    public void Map_WhenUnitIsValid_ReturnsExpectedDimension(
        MeasurementUnit unit,
        Dimension expected
    )
    {
        Size.Map(unit).Should().Be(expected);
    }

    [Fact]
    public void Map_WhenUnitIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        var act = () => Size.Map((MeasurementUnit)99);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
