using ClubAPI.Models.DTO;
using FluentValidation;

namespace ClubAPI.Validation;

public class CreateUpdateClubDtoValidator : AbstractValidator<CreateUpdateClubDto>
{
    private static readonly string[] AllowedCategories =
        ["Спорт", "IT", "Мистецтво", "Музика", "Наука"];

    public CreateUpdateClubDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Назва гуртка обов'язкова.")
            .Length(3, 50).WithMessage("Назва гуртка має бути від 3 до 50 символів.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Категорія обов'язкова.")
            .Must(cat => AllowedCategories.Contains(cat))
            .WithMessage("Категорія має бути однією з: Спорт, IT, Мистецтво, Музика, Наука.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum().WithMessage("Некоректний день тижня.");

        RuleFor(x => x.Capacity)
            .InclusiveBetween(1, 30).WithMessage("Кількість місць має бути від 1 до 30.");
        
        RuleFor(x => x.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Назва гуртка не може складатися лише з пробілів.");
    }
}

public class CreateEnrollmentDtoValidator : AbstractValidator<CreateEnrollmentDto>
{
    public CreateEnrollmentDtoValidator()
    {
        RuleFor(x => x.Grade)
            .InclusiveBetween(1, 11).WithMessage("Клас має бути від 1 до 11.");
    }
}