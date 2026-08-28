using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Sequence
{
    public interface ISequenceService : ISjcEBookingDomainServiceBase
    {
        Task<string> GenerateAsync(string businessType);

        // Task<string> GenerateARSeqAsync();
        // Task<string> GenerateAPSeqAsync();

        // /// <summary>
        // /// 计算 IMP EXP
        // /// </summary>
        // /// <param name="origin"></param>
        // /// <returns></returns>
        // Task<string> ResolveImportExportType(string origin);

        Task<string> GenerateWarehouseSeqAsync();
    }
}
