using DigiHub.Application.DTOs.Auth;
using DigiHub.Application.Interfaces;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Domain.Entities;
using DigiHub.Domain.Exceptions;

namespace DigiHub.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordService _passwordService;

    public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator, IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordService = passwordService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var existing = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
            throw new BadRequestException("Email already exists.");

        var user = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordService.Hash(dto.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            Token = _jwtTokenGenerator.GenerateToken(user),
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString()
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !_passwordService.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Email or password is invalid.");

        return new AuthResponseDto
        {
            Token = _jwtTokenGenerator.GenerateToken(user),
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString()
        };
    }
}
