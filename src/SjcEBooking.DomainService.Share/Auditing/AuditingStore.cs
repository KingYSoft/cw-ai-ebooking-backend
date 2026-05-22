using System.Threading.Tasks;
using Abp.Auditing;
using Abp.Dependency;
using Abp.Domain.Repositories;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;

namespace SjcEBooking.DomainService.Share.Auditing
{
    /// <summary>
    /// Implements <see cref="IAuditingStore"/> to save auditing informations to database.
    /// </summary>
    public class AuditingStore : IAuditingStore, ITransientDependency
    {
        private readonly IAuditLogRepository _auditLogRepository;

        /// <summary>
        /// Creates  a new <see cref="AuditingStore"/>.
        /// </summary>
        public AuditingStore(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public virtual Task SaveAsync(AuditInfo auditInfo)
        {
            return _auditLogRepository.InsertAsync(AUDIT_LOG.CreateFromAuditInfo(auditInfo));
        }

        public virtual void Save(AuditInfo auditInfo)
        {
            _auditLogRepository.Insert(AUDIT_LOG.CreateFromAuditInfo(auditInfo));
        }
    }
}