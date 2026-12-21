using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Services;

public interface IGiftPointService
{
    Task<GiftPointDTO> GetBalanceAsync(long userId);
    Task<decimal> CalculateDiscountAndDeductAsync(long userId, int pointsToRedeem);
    Task AwardPointsForPurchaseAsync(long userId, decimal orderAmount);
    Task RefundPointsAsync(long userId, int pointsToRefund);
}

public class GiftPointService : IGiftPointService
{
    private readonly BookstoreDbContext _context;
    private const decimal RedemptionRate = 0.01m; // 100 points = $1.00
    private const int EarnedPerDollar = 10;        // $1.00 = 10 points

    public GiftPointService(BookstoreDbContext context)
    {
        _context = context;
    }

    public async Task<GiftPointDTO> GetBalanceAsync(long userId)
    {
        var giftPoint = await _context.GiftPoints.FirstOrDefaultAsync(gp => gp.UserId == userId);
        if (giftPoint == null)
        {
            giftPoint = new GiftPoint { UserId = userId, AvailablePoints = 500, LifetimePoints = 500 };
            _context.GiftPoints.Add(giftPoint);
            await _context.SaveChangesAsync();
        }

        var cashValue = Math.Round(giftPoint.AvailablePoints * RedemptionRate, 2);

        return new GiftPointDTO(
            giftPoint.Id,
            userId,
            giftPoint.AvailablePoints,
            giftPoint.LifetimePoints,
            cashValue,
            giftPoint.UpdatedAt
        );
    }

    public async Task<decimal> CalculateDiscountAndDeductAsync(long userId, int pointsToRedeem)
    {
        if (pointsToRedeem <= 0) return 0m;

        var giftPoint = await _context.GiftPoints.FirstOrDefaultAsync(gp => gp.UserId == userId);
        if (giftPoint == null)
        {
            throw new ResourceNotFoundException($"Gift points account not found for user: {userId}");
        }

        if (giftPoint.AvailablePoints < pointsToRedeem)
        {
            throw new BadRequestException($"Insufficient gift points. Available: {giftPoint.AvailablePoints}");
        }

        giftPoint.AvailablePoints -= pointsToRedeem;
        giftPoint.UpdatedAt = DateTime.UtcNow;

        var txn = new GiftPointTransaction
        {
            UserId = userId,
            Points = -pointsToRedeem,
            Type = "REDEEMED",
            Description = "Redeemed at checkout for discount",
            CreatedAt = DateTime.UtcNow
        };

        _context.GiftPointTransactions.Add(txn);
        await _context.SaveChangesAsync();

        return Math.Round(pointsToRedeem * RedemptionRate, 2);
    }

    public async Task AwardPointsForPurchaseAsync(long userId, decimal orderAmount)
    {
        if (orderAmount <= 0) return;

        var pointsEarned = (int)Math.Floor(orderAmount * EarnedPerDollar);
        if (pointsEarned <= 0) return;

        var giftPoint = await _context.GiftPoints.FirstOrDefaultAsync(gp => gp.UserId == userId);
        if (giftPoint == null)
        {
            giftPoint = new GiftPoint { UserId = userId, AvailablePoints = pointsEarned, LifetimePoints = pointsEarned };
            _context.GiftPoints.Add(giftPoint);
        }
        else
        {
            giftPoint.AvailablePoints += pointsEarned;
            giftPoint.LifetimePoints += pointsEarned;
            giftPoint.UpdatedAt = DateTime.UtcNow;
        }

        var txn = new GiftPointTransaction
        {
            UserId = userId,
            Points = pointsEarned,
            Type = "EARNED",
            Description = "Earned from order completion",
            CreatedAt = DateTime.UtcNow
        };

        _context.GiftPointTransactions.Add(txn);
        await _context.SaveChangesAsync();
    }

    public async Task RefundPointsAsync(long userId, int pointsToRefund)
    {
        if (pointsToRefund <= 0) return;

        var giftPoint = await _context.GiftPoints.FirstOrDefaultAsync(gp => gp.UserId == userId);
        if (giftPoint == null) return;

        giftPoint.AvailablePoints += pointsToRefund;
        giftPoint.UpdatedAt = DateTime.UtcNow;

        var txn = new GiftPointTransaction
        {
            UserId = userId,
            Points = pointsToRefund,
            Type = "REFUNDED",
            Description = "Refunded due to order cancellation",
            CreatedAt = DateTime.UtcNow
        };

        _context.GiftPointTransactions.Add(txn);
        await _context.SaveChangesAsync();
    }
}
