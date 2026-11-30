using PharmaStock.Application.Common;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Application.Inventory.Notifications;

namespace PharmaStock.Application.Inventory.Events;

/// <summary>Turns inventory events into notifications that users see in the application.</summary>
public class NotificationObserver : IInventoryObserver
{
    private readonly NotificationFactory _factory;
    private readonly INotificationRepository _notifications;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;

    public NotificationObserver(
        NotificationFactory factory,
        INotificationRepository notifications,
        IUnitOfWork unitOfWork,
        TimeProvider time)
    {
        _factory = factory;
        _notifications = notifications;
        _unitOfWork = unitOfWork;
        _time = time;
    }

    public async Task OnEventAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default)
    {
        var notification = _factory.Create(inventoryEvent, _time.UtcNow());

        // The daily check raises the same events again; one unread notice per problem is enough.
        if (await _notifications.HasUnreadAsync(notification.Type, notification.MedicineId, notification.BatchId, cancellationToken))
            return;

        await _notifications.AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
