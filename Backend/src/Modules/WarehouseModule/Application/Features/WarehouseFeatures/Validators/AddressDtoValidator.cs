using FluentValidation;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Validators;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.Street)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Address street is required.")
            .Must(AddressValidator.IsStreetValid)
            .WithMessage($"Address street must be between {AddressValidator.StreetMinLength} and {AddressValidator.StreetMaxLength} characters.");

        RuleFor(x => x.City)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Address city is required.")
            .Must(AddressValidator.IsCityValid)
            .WithMessage($"Address city must be between {AddressValidator.CityMinLength} and {AddressValidator.CityMaxLength} characters.");

        RuleFor(x => x.State)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Address state is required.")
            .Must(AddressValidator.IsStateValid)
            .WithMessage($"Address state must be between {AddressValidator.StateMinLength} and {AddressValidator.StateMaxLength} characters.");

        RuleFor(x => x.Country)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Address country is required.")
            .Must(AddressValidator.IsCountryValid)
            .WithMessage($"Address country must be between {AddressValidator.CountryMinLength} and {AddressValidator.CountryMaxLength} characters.");

        RuleFor(x => x.PostalCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Address postal code is required.")
            .Must(AddressValidator.IsPostalCodeValid)
            .WithMessage($"Address postal code must be between {AddressValidator.PostalCodeMinLength} and {AddressValidator.PostalCodeMaxLength} characters.");
    }
}
