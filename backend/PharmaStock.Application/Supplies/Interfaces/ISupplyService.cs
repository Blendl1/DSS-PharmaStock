using PharmaStock.Application.Common;
using PharmaStock.Application.Supplies.Dtos;

namespace PharmaStock.Application.Supplies.Interfaces;

public interface ISupplyService
{
    Task<PagedResult<SupplyListItemDto>> SearchAsync(SupplyQuery query, CancellationToken cancellationToken = default);

    Task<SupplyDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<SupplyDto> CreateAsync(SaveSupplyRequest request, CancellationToken cancellationToken = default);

    Task<SupplyDto> UpdateAsync(int id, SaveSupplyRequest request, CancellationToken cancellationToken = default);

    Task<SupplyDto> CancelAsync(int id, CancellationToken cancellationToken = default);

    Task<SupplyDto> ReceiveAsync(int id, ReceiveSupplyRequest request, CancellationToken cancellationToken = default);
}
