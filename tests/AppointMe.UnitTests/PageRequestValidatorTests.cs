using AppointMe.Api.Models.Common;
using FluentValidation.TestHelper;

namespace AppointMe.UnitTests;

public class PageRequestValidatorTests
{
    private readonly PageRequestValidator _validator = new PageRequestValidator();

    [Fact]
    public void DefaultValues_HaveNoErrors()
    {
        var request = new PageRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PageZero_HasError()
    {
        var request = new PageRequest { Page = 0 };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void PageSizeOutOfRange_HasError(int pageSize)
    {
        var request = new PageRequest { PageSize = pageSize };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }
}
