using Almostengr.Common.DomainServices.Results;
using Almostengr.EmailNotifications.Shared;
using MimeKit;

namespace Almostengr.EmailNotifications.DomainServices.Interfaces;

public interface IReadEmailService
{
    Task<Result<List<MimeMessage>>> ReadAllAsync(string folderName = EmailConstants.Inbox);
    Task<Result<string>> DeleteAsync(List<int> messageIds, string folderName = EmailConstants.Inbox);
    Task<Result<string>> MarkAsReadAsync(List<int> messageIds, string folderName = EmailConstants.Inbox);
}