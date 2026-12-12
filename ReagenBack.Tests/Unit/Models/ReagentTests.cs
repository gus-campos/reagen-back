using System.ComponentModel.DataAnnotations;
using ReagenBack.Core.Models;

namespace ReagenBack.Tests.Unit.Models;

public class ReagentCreateDtoTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validation_EmptyName_ShouldFail(string? name)
    {
        var dto = new ReagentCreateDto { Name = name! };

        Assert.False(IsValid(dto));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void Validation_NameLength_ShouldRespectLimit(int length, bool expected)
    {
        var dto = new ReagentCreateDto { Name = new string('a', length) };

        Assert.Equal(expected, IsValid(dto));
    }

    private static bool IsValid(object dto) =>
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            validationResults: null,
            validateAllProperties: true
        );
}
