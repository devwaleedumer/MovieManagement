using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Application.Authentication.Token;

public record TokenRequest(string Email, string Password);

public sealed class TokenRequestValidator : AbstractValidator<TokenRequest>
{
    public TokenRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6);
    }
}