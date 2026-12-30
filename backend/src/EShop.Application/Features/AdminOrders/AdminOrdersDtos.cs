using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.AdminOrders;

public sealed record AdminUpdateOrderStatusRequest(
    [Required, StringLength(32)] string Status);
