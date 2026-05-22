using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Dependency;

namespace SjcEBooking.Application
{
  public interface ISjcEBookingApplicationBase : IApplicationService, ITransientDependency
  {
  }

  // public interface ISjcEBookingApplicationBase<TEntityDto>
  //  : ISjcEBookingApplicationBase<TEntityDto, int>
  //  where TEntityDto : IEntityDto<int>
  // {

  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey>
  //    : ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, PagedAndSortedResultRequestDto>
  //    where TEntityDto : IEntityDto<TPrimaryKey>
  // {

  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, in TGetAllInput>
  //   : ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, TGetAllInput, TEntityDto, TEntityDto>
  //   where TEntityDto : IEntityDto<TPrimaryKey>
  //     where TGetAllInput : IPagedAndSortedResultRequest
  // {

  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, in TGetAllInput, in TCreateInput>
  //    : ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, TGetAllInput, TCreateInput, TCreateInput>
  //    where TEntityDto : IEntityDto<TPrimaryKey>
  //     where TGetAllInput : IPagedAndSortedResultRequest
  //    where TCreateInput : IEntityDto<TPrimaryKey>
  // {

  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, in TGetAllInput, in TCreateInput, in TUpdateInput>
  //    : ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, TGetAllInput, TCreateInput, TUpdateInput, EntityDto<TPrimaryKey>>
  //    where TEntityDto : IEntityDto<TPrimaryKey>
  //     where TGetAllInput : IPagedAndSortedResultRequest
  //     where TCreateInput : IEntityDto<TPrimaryKey>
  //    where TUpdateInput : IEntityDto<TPrimaryKey>
  // {

  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, in TGetAllInput, in TCreateInput, in TUpdateInput, in TGetInput>
  //   : ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, TGetAllInput, TCreateInput, TUpdateInput, TGetInput, EntityDto<TPrimaryKey>>
  //   where TEntityDto : IEntityDto<TPrimaryKey>
  //     where TGetAllInput : IPagedAndSortedResultRequest
  //     where TCreateInput : IEntityDto<TPrimaryKey>
  //   where TUpdateInput : IEntityDto<TPrimaryKey>
  //   where TGetInput : IEntityDto<TPrimaryKey>
  // {
  // }
  // public interface ISjcEBookingApplicationBase<TEntityDto, TPrimaryKey, in TGetAllInput, in TCreateInput, in TUpdateInput, in TGetInput, in TDeleteInput>
  //     : IAsyncDapperCrudAppService<TEntityDto, TPrimaryKey, TGetAllInput, TCreateInput, TUpdateInput, TGetInput, TDeleteInput>, ITransientDependency
  //     where TEntityDto : IEntityDto<TPrimaryKey>
  //     where TGetAllInput : IPagedAndSortedResultRequest
  //     where TCreateInput : IEntityDto<TPrimaryKey>
  //     where TUpdateInput : IEntityDto<TPrimaryKey>
  //     where TGetInput : IEntityDto<TPrimaryKey>
  //     where TDeleteInput : IEntityDto<TPrimaryKey>
  // {
  // }

}