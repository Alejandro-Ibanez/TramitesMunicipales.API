using FluentValidation;
using TramitesMunicipales.API.Application.Dtos;

namespace TramitesMunicipales.API.Application.Validators
{
    public class CreateSolicitudValidator : AbstractValidator<CreateSolicitudDto>
    {
        public CreateSolicitudValidator()
        {
            RuleFor(x => x.Ciudadano)
                .NotEmpty().WithMessage("El nombre del ciudadano es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.Tipo)
                .IsInEnum().WithMessage("El tipo de trámite seleccionado no es válido.");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("La descripción es obligatoria.")
                .MinimumLength(10).WithMessage("La descripción debe tener al menos 10 caracteres.")
                .MaximumLength(500).WithMessage("La descripción no puede exceder los 500 caracteres.");

            RuleFor(x => x.Prioridad)
                .IsInEnum().WithMessage("La prioridad seleccionada no es válida.");
        }
    }
}
