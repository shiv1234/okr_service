namespace OKRService.EF
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public partial class OkrServiceDbContext
    {
        public string ConnectionString { get; set; }
        public OkrServiceDbContext(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
