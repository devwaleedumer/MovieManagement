using FluentValidation;
using MovieManagement.Application.Authentication.Token;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Application.Authentication.Identity;

public sealed record RefreshRequest(
    string RefreshToken);

public sealed class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty();
    }
}