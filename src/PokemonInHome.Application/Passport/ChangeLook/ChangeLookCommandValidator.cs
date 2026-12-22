using System.Linq.Expressions;
using FluentValidation;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Passport.ChangeLook;

internal sealed class ChangeLookCommandValidator : AbstractValidator<ChangeLookCommand>
{
    public ChangeLookCommandValidator()
    {
        Part(command => command.Look.Body, TrainerLook.Bodies);
        Part(command => command.Look.Skin, TrainerLook.Skins);
        Part(command => command.Look.Eyes, TrainerLook.EyeColors);
        Part(command => command.Look.Hair, TrainerLook.Hairs);
        Part(command => command.Look.HairColor, TrainerLook.HairColors);
        Part(command => command.Look.Hat, TrainerLook.Hats);
        Part(command => command.Look.Shirt, TrainerLook.Shirts);
        Part(command => command.Look.ShirtColor, TrainerLook.ShirtColors);
        Part(command => command.Look.Pants, TrainerLook.PantsKinds);
        Part(command => command.Look.PantsColor, TrainerLook.PantsColors);
        Part(command => command.Look.Shoes, TrainerLook.ShoeKinds);
    }

    private void Part(Expression<Func<ChangeLookCommand, int>> part, int count) => RuleFor(part).InclusiveBetween(0, count - 1);
}
