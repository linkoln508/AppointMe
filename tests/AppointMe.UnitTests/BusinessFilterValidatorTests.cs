using AppointMe.Api.Models.Businesses;
using FluentValidation.TestHelper;

namespace AppointMe.UnitTests;

public class BusinessFilterValidatorTests
{
    private readonly BusinessFilterValidator _validator = new BusinessFilterValidator();

    [Theory]
    [InlineData("name")]
    [InlineData("-name")]
    [InlineData("newest")]
    public void AllowedSort_HasNoErrors(string sort)
    {
        var filter = new BusinessFilter { Sort = sort };

        var result = _validator.TestValidate(filter);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("price")]
    [InlineData("name desc")]
    [InlineData("Name; DROP TABLE businesses")]
    public void UnknownSort_HasError(string sort)
    {
        var filter = new BusinessFilter { Sort = sort };

        var result = _validator.TestValidate(filter);

        result.ShouldHaveValidationErrorFor(x => x.Sort);
    }
}
