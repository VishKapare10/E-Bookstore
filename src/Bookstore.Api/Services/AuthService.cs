using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Bookstore.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(AuthRequest request);
    Task<UserDTO> GetProfileAsync(long userId);
    Task<AddressDTO> AddAddressAsync(long userId, AddressDTO dto);
    string GenerateJwtToken(User user);
}

public class AuthService : IAuthService
{
    private readonly BookstoreDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(BookstoreDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            throw new BadRequestException("Username is already taken");
        }

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new BadRequestException("Email is already registered");
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Phone = request.Phone,
            Role = "ROLE_CUSTOMER",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // 500 Starter Gift Points
        var giftPoint = new GiftPoint
        {
            UserId = user.Id,
            AvailablePoints = 500,
            LifetimePoints = 500,
            UpdatedAt = DateTime.UtcNow
        };
        _context.GiftPoints.Add(giftPoint);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponse(
            Token: token,
            TokenType: "Bearer",
            UserId: user.Id,
            Username: user.Username,
            Email: user.Email,
            FullName: user.FullName,
            Role: user.Role,
            AvailableGiftPoints: 500
        );
    }

    public async Task<AuthResponse> LoginAsync(AuthRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            throw new BadRequestException("Invalid username/email or password");
        }

        var token = GenerateJwtToken(user);
        var availablePoints = await _context.GiftPoints
            .Where(gp => gp.UserId == user.Id)
            .Select(gp => gp.AvailablePoints)
            .FirstOrDefaultAsync();

        return new AuthResponse(
            Token: token,
            TokenType: "Bearer",
            UserId: user.Id,
            Username: user.Username,
            Email: user.Email,
            FullName: user.FullName,
            Role: user.Role,
            AvailableGiftPoints: availablePoints
        );
    }

    public async Task<UserDTO> GetProfileAsync(long userId)
    {
        var user = await _context.Users
            .Include(u => u.Addresses)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            throw new ResourceNotFoundException($"User not found with id: {userId}");
        }

        var points = await _context.GiftPoints
            .Where(gp => gp.UserId == userId)
            .Select(gp => gp.AvailablePoints)
            .FirstOrDefaultAsync();

        var addressDtos = user.Addresses.Select(a => new AddressDTO(
            a.Id, a.RecipientName, a.Street, a.City, a.State, a.PostalCode, a.Country, a.IsDefault
        )).ToList();

        return new UserDTO(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.Phone,
            user.Role,
            addressDtos,
            points
        );
    }

    public async Task<AddressDTO> AddAddressAsync(long userId, AddressDTO dto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new ResourceNotFoundException($"User not found with id: {userId}");
        }

        if (dto.IsDefault)
        {
            var userAddresses = await _context.Addresses.Where(a => a.UserId == userId).ToListAsync();
            foreach (var a in userAddresses)
            {
                a.IsDefault = false;
            }
        }

        var address = new Address
        {
            UserId = userId,
            RecipientName = dto.RecipientName,
            Street = dto.Street,
            City = dto.City,
            State = dto.State,
            PostalCode = dto.PostalCode,
            Country = dto.Country ?? "India",
            IsDefault = dto.IsDefault
        };

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();

        return new AddressDTO(address.Id, address.RecipientName, address.Street, address.City, address.State, address.PostalCode, address.Country, address.IsDefault);
    }

    public string GenerateJwtToken(User user)
    {
        var secret = _config["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "BookstoreApi",
            audience: _config["Jwt:Audience"] ?? "BookstoreClient",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
