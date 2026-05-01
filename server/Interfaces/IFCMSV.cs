namespace Message_app.Interfaces;

public interface IFcmService
{
    Task SendNotificationAsync(string userId, string title, string body, string? postId = null);
}