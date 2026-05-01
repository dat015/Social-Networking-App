namespace Message_app.Interfaces
{
    public interface IImageDescriptionSV
    {
        Task<string> GenerateImageDescriptionAsync(string imageUrl);
    }
}