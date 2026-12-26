namespace MiniSupermarket.WinForms
{
    public static class ApiClientService
    {
        // Đổi port cho đúng với API của bạn, giữ nguyên "/api/" ở cuối
        public static readonly HttpClient Client = new()
        {
            BaseAddress = new Uri("https://localhost:7220/api/")
        };
    }
}