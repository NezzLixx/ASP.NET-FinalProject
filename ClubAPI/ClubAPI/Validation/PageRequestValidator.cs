using ClubAPI.Models.DTO;
using FluentValidation;

namespace ClubAPI.Validation;

public class PageRequestValidator<T> : AbstractValidator<PageRequest<T>> where T : class
{
    public PageRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Номер сторінки (page) має бути не менше 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Розмір сторінки (pageSize) має бути від 1 до 100.");
    }
}