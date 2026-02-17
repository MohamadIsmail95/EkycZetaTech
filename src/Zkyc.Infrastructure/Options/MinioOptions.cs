namespace Zkyc.Infrastructure.Options;


public sealed class MinioOptions
{
    public const string SectionName = "Minio";
    public string Endpoint { get; init; } = "http://localhost:9000";
    public string AccessKey { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
    public Dictionary<string,string> Buckets {get; init;} = new();
}