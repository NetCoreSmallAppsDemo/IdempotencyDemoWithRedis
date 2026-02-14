namespace IdempotencyDemoWithRedis
{
    /// <summary>
    /// Repsons saklayacağız
    /// </summary>
    public sealed record IdempotenceRecord
    {

        public int StatusCode { get; set; }
        public string ResponseBody { get; set; }
        public string ContentType { get; set; }

    }
}
