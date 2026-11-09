using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.BackJobs
{
    public class SqlServerBackgroundJobStore : IBackgroundJobStore, ITransientDependency
    {
        private readonly ITBackgroundJobInfoRepository _backgroundJobRepository;
        private readonly IFacadeConfiguration _configuration;
        private readonly string _execEnv;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public SqlServerBackgroundJobStore(ITBackgroundJobInfoRepository backgroundJobRepository,
            IUnitOfWorkManager unitOfWorkManager,
            IFacadeConfiguration configuration)
        {
            _backgroundJobRepository = backgroundJobRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _configuration = configuration;
            _execEnv = "EBOOKING" + "_" + _configuration.AppName;
        }
        public async Task<BackgroundJobInfo> GetAsync(long jobId)
        {
            return await _unitOfWorkManager.WithUnitOfWorkAsync(() =>
            {
                var entity = _backgroundJobRepository.GetAllReadonly()
                    .Where(x => x.Id == jobId && x.exec_env == _execEnv)
                    .FirstOrDefault();
                if (entity == null)
                    return null;
                return Task.FromResult(entity.ToInfo());
            });
        }
        public BackgroundJobInfo Get(long jobId)
        {
            return _unitOfWorkManager.WithUnitOfWork(() =>
            {
                var entity = _backgroundJobRepository.GetAllReadonly()
                    .Where(x => x.Id == jobId && x.exec_env == _execEnv)
                    .FirstOrDefault();
                if (entity == null)
                    return null;
                return entity.ToInfo();
            });
        }
        public async Task InsertAsync(BackgroundJobInfo jobInfo)
        {
            await _unitOfWorkManager.WithUnitOfWorkAsync(async () =>
            {
                var entity = jobInfo.ToJob();
                entity.exec_env = _execEnv;
                entity.Id = await _backgroundJobRepository.InsertAndGetIdAsync(entity);
                jobInfo.Id = entity.Id;
            });
        }
        public void Insert(BackgroundJobInfo jobInfo)
        {
            _unitOfWorkManager.WithUnitOfWork(() =>
            {
                var entity = jobInfo.ToJob();
                entity.exec_env = _execEnv;
                entity.Id = _backgroundJobRepository.InsertAndGetId(entity);
                jobInfo.Id = entity.Id;
            });
        }

        public virtual async Task<List<BackgroundJobInfo>> GetWaitingJobsAsync(int MaxResultCount)
        {
            var waitingJobs = _unitOfWorkManager.WithUnitOfWork(() =>
            {
                return _backgroundJobRepository.GetAllReadonly()
                    .Where(t => t.exec_env == _execEnv && t.is_abandoned != 1 && t.next_try_time <= Clock.Now)
                    //  .Where(t => t.isabandoned != 1 && t.nexttrytime <= Clock.Now)
                    .OrderByDescending(t => t.priority)
                    .ThenBy(t => t.try_count)
                    .ThenBy(t => t.next_try_time)
                    .Take(MaxResultCount);
            });
            var list = new List<BackgroundJobInfo>();
            foreach (var job in waitingJobs)
            {
                list.Add(job.ToInfo());
            }
            return await Task.FromResult(list);
        }

        public List<BackgroundJobInfo> GetWaitingJobs(int MaxResultCount)
        {
            var waitingJobs = _unitOfWorkManager.WithUnitOfWork(() =>
           {
               return _backgroundJobRepository.GetAllReadonly()
                   .Where(t => t.exec_env == _execEnv && t.is_abandoned != 1 && t.next_try_time <= Clock.Now)
                   //  .Where(t => t.isabandoned != 1 && t.nexttrytime <= Clock.Now)
                   .OrderByDescending(t => t.priority)
                   .ThenBy(t => t.try_count)
                   .ThenBy(t => t.next_try_time)
                   .Take(MaxResultCount);
           });
            var list = new List<BackgroundJobInfo>();
            foreach (var job in waitingJobs)
            {
                list.Add(job.ToInfo());
            }
            return list;
        }

        public async Task DeleteAsync(BackgroundJobInfo jobInfo)
        {
            await _unitOfWorkManager.WithUnitOfWorkAsync(async () =>
            {
                if (jobInfo == null)
                    return;
                await _backgroundJobRepository.DeleteAsync(x => x.Id == jobInfo.Id && x.exec_env == _execEnv);
            });
        }

        public void Delete(BackgroundJobInfo jobInfo)
        {
            _unitOfWorkManager.WithUnitOfWork(() =>
            {
                if (jobInfo == null)
                    return;
                _backgroundJobRepository.Delete(x => x.Id == jobInfo.Id && x.exec_env == _execEnv);
            });
        }

        public async Task UpdateAsync(BackgroundJobInfo jobInfo)
        {
            await _unitOfWorkManager.WithUnitOfWorkAsync(async () =>
            {
                var entity = await _backgroundJobRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == jobInfo.Id && x.exec_env == _execEnv);
                if (entity == null)
                    return;

                jobInfo.ApplyToJob(entity);
                await _backgroundJobRepository.UpdateAsync(entity);
            });
        }
        public void Update(BackgroundJobInfo jobInfo)
        {
            _unitOfWorkManager.WithUnitOfWork(() =>
            {
                var entity = _backgroundJobRepository.GetAll()
                    .FirstOrDefault(x => x.Id == jobInfo.Id && x.exec_env == _execEnv);
                if (entity == null)
                    return;

                jobInfo.ApplyToJob(entity);
                _backgroundJobRepository.Update(entity);
            });
        }
    }

    public static class BackgroundJobConvert
    {
        public static void ApplyToJob(this BackgroundJobInfo info, T_BACKGROUND_JOB_INFO job)
        {
            job.is_abandoned = info.IsAbandoned ? 1 : 0;
            job.job_args = info.JobArgs;
            job.job_type = info.JobType;
            job.last_try_time = info.LastTryTime;
            job.next_try_time = info.NextTryTime;
            job.priority = (int)info.Priority;
            job.try_count = info.TryCount;
        }

        public static T_BACKGROUND_JOB_INFO ToJob(this BackgroundJobInfo info)
        {
            return new T_BACKGROUND_JOB_INFO
            {
                CreationTime = info.CreationTime,
                CreatorUserId = info.CreatorUserId,
                Id = info.Id,
                is_abandoned = info.IsAbandoned ? 1 : 0,
                job_args = info.JobArgs,
                job_type = info.JobType,
                last_try_time = info.LastTryTime,
                next_try_time = info.NextTryTime,
                priority = (int)info.Priority,
                try_count = info.TryCount,
            };
        }
        public static BackgroundJobInfo ToInfo(this T_BACKGROUND_JOB_INFO job)
        {
            return new BackgroundJobInfo
            {
                CreationTime = job.CreationTime,
                CreatorUserId = job.CreatorUserId,
                Id = job.Id,
                IsAbandoned = job.is_abandoned == 1 ? true : false,
                JobArgs = job.job_args,
                JobType = job.job_type,
                LastTryTime = job.last_try_time,
                NextTryTime = job.next_try_time,
                Priority = (BackgroundJobPriority)job.priority,
                TryCount = (short)job.try_count,
            };
        }
    }
}
