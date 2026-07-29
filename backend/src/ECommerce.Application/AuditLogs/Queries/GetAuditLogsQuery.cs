using ECommerce.Application.AuditLogs.DTOs;
using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.AuditLogs.Queries;

public record GetAuditLogsQuery(PaginationQuery Pagination, AuditAction? Action, Guid? UserId, DateTimeOffset? FromUtc, DateTimeOffset? ToUtc)
    : IRequest<PagedResult<AuditLogDto>>;

public class GetAuditLogsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAuditLogsQuery, PagedResult<AuditLogDto>>
{
    private static readonly IReadOnlyDictionary<string, string> SortableFields = new Dictionary<string, string>
    {
        ["createdat"] = nameof(Domain.Entities.AuditLog.CreatedAtUtc),
        ["action"] = nameof(Domain.Entities.AuditLog.Action)
    };

    public async Task<PagedResult<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken ct)
    {
        var query = unitOfWork.AuditLogs.Query();

        if (request.Action is not null) query = query.Where(a => a.Action == request.Action);
        if (request.UserId is not null) query = query.Where(a => a.UserId == request.UserId);
        if (request.FromUtc is not null) query = query.Where(a => a.CreatedAtUtc >= request.FromUtc);
        if (request.ToUtc is not null) query = query.Where(a => a.CreatedAtUtc <= request.ToUtc);

        return await query.ToPagedResultAsync(
            request.Pagination,
            a => new AuditLogDto(a.Id, a.UserId, a.UserEmail, a.Action, a.EntityName, a.EntityId, a.OldValues, a.NewValues, a.IpAddress, a.CreatedAtUtc),
            SortableFields,
            defaultSortField: nameof(Domain.Entities.AuditLog.CreatedAtUtc),
            ct);
    }
}
