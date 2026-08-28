

using Abp.BlobStoring;
using Abp.BlobStoring.Azure;
using Abp.Dependency;
using Abp.Runtime.Session;

namespace SjcEBooking.DomainService
{
  public class MyDefaultAzureBlobNameCalculator : IAzureBlobNameCalculator, ITransientDependency
  {
    protected IAbpSession AbpSession { get; }

    public MyDefaultAzureBlobNameCalculator(IAbpSession session)
    {
      AbpSession = session;
    }

    public virtual string Calculate(BlobProviderArgs args)
    {
      return $"{args.BlobName}";
    }
  }
}