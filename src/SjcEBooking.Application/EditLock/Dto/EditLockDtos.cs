namespace SjcEBooking.Application.EditLock.Dto
{
    public class EditLockAcquireInput
    {
        public string business_type { get; set; }
        public string pk { get; set; }
    }

    public class EditLockReleaseInput
    {
        public string business_type { get; set; }
        public string pk { get; set; }
    }

    public class EditLockInfoDto
    {
        public string BusinessType { get; set; }
        public string Pk { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
    }

    public class EditLockResultDto
    {
        public bool Acquired { get; set; }
        public bool Blocked { get; set; }
        public string Message { get; set; }
        public EditLockInfoDto Lock { get; set; }
    }
}
