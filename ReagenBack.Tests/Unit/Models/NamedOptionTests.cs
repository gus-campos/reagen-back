using System.ComponentModel.DataAnnotations;
using ReagenBack.Core.Models;

namespace ReagenBack.Tests.Unit.Models;

public class NamedOptionCreateDtoTests
{
    public static TheoryData<NamedOptionCreateDto> Dtos =>
        new()
        {
            new SupplierCreateDto(),
            new FundingSourceCreateDto(),
            new LaboratoryCreateDto(),
            new ControlAgencyCreateDto(),
        };

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validation_EmptyName_ShouldFail(string? name)
    {
        var dto = new SupplierCreateDto { Name = name! };

        Assert.False(IsValid(dto));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void Validation_NameLength_ShouldRespectLimit(int length, bool expected)
    {
        var dto = new SupplierCreateDto { Name = new string('a', length) };

        Assert.Equal(expected, IsValid(dto));
    }

    // Ensures every DTO inherits the base validation
    [Theory]
    [MemberData(nameof(Dtos))]
    public void Validation_DtoWithoutName_ShouldFail(NamedOptionCreateDto dto)
    {
        dto.Name = "";

        Assert.False(IsValid(dto));
    }

    private static bool IsValid(object dto) =>
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            validationResults: null,
            validateAllProperties: true
        );
}
