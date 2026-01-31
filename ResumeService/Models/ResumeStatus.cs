namespace ResumeService.Models
{
    /// <summary>
    /// Processing status for a resume through the asynchronous parsing pipeline.
    /// </summary>
    public enum ResumeStatus
    {
        Pending = 0,
        Processing = 1,
        Completed = 2,
        Failed = 3
    }
}