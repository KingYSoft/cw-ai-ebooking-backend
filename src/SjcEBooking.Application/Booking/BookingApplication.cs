using Abp.Application.Services.Dto;
using Facade.AutoMapper;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking
{
    public class BookingApplication : SjcEBookingApplicationBase, IBookingApplication
    {
        private static readonly HashSet<string> BookingAllowedKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "pk",
            "bkg_consign_no",
            "bkg_booking_reference",
            "bkg_transport_mode",
            "bkg_shipment_status",
            "bkg_phase",
            "bkg_origin",
            "bkg_destination",
            "bkg_etd",
            "bkg_eta",
            "bkg_cargo_ready",
            "bkg_po_number",
            "bkg_so_number",
        };

        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;

        public BookingApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
        }

        public static IQueryable<EBOOKING_BKG_BOOKING> ApplyBookings(
            IQueryable<EBOOKING_BKG_BOOKING> query,
            BookingQueryPageInput input,
            string orgHeaderPk)
        {
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return query.Where(x => false);
            }

            input ??= new BookingQueryPageInput();
            input.filters ??= new List<BookingQueryPageInputDto>();

            var filters = input.filters.Select(x => new QueryFilterDto
            {
                key = x.key,
                op = x.op,
                val = x.val,
                start = x.start,
                end = x.end,
            }).ToList();

            return query
                .Where(x => x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0)
                .ApplyFilters(filters, BookingAllowedKeys);
        }

        public async Task<BookingQueryPageOutput> QueryPage(BookingQueryPageInput input)
        {
            input ??= new BookingQueryPageInput();
            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return new BookingQueryPageOutput(0, new List<EbookingBkgBookingDtoOutput>());
            }

            var query = _repositoryService.EbookingBkgBookingRepository.GetAllReadonly();
            query = ApplyBookings(query, input, orgHeaderPk);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<EbookingBkgBookingDtoOutput>>(items);
            return new BookingQueryPageOutput(totalCount, dtos);
        }

        public async Task<BookingDetailOutput> Detail(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var entity = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == pk &&
                    x.bkg_org_header_pk == orgHeaderPk &&
                    x.bkg_is_cancelled == 0);

            if (entity == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            return ObjectMapper.Map<BookingDetailOutput>(entity);
        }

        public async Task<BookingSaveOutput> Save(BookingSaveInput input)
        {
            input ??= new BookingSaveInput();
            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            EBOOKING_BKG_BOOKING entity;
            if (input.Id > 0)
            {
                entity = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                    .FirstOrDefaultAsync(x =>
                        x.Id == input.Id &&
                        x.bkg_org_header_pk == orgHeaderPk &&
                        x.bkg_is_cancelled == 0);

                if (entity == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }

                // 更新字段，确保基础字段和隔离字段不被输入覆盖。
                entity = ObjectMapper.Map(input, entity, opt =>
                {
                    opt.ForMember(d => d.Id, opt => opt.Ignore())
                        .ForMember(d => d.pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_org_header_pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_is_cancelled, opt => opt.Ignore())
                        .ForMember(d => d.create_user, opt => opt.Ignore())
                        .ForMember(d => d.CreatorUserId, opt => opt.Ignore())
                        .ForMember(d => d.CreationTime, opt => opt.Ignore())
                        .ForMember(d => d.LastModifierUserId, opt => opt.Ignore())
                        .ForMember(d => d.LastModificationTime, opt => opt.Ignore());
                });
                await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(entity);
            }
            else
            {
                input.Id = 0;
                entity = ObjectMapper.Map<EBOOKING_BKG_BOOKING>(input);
                entity.Id = 0;
                entity.pk = Guid.NewGuid().ToString();
                entity.bkg_org_header_pk = orgHeaderPk;
                entity.bkg_is_cancelled = 0;
                entity.Id = await _repositoryService.EbookingBkgBookingRepository.InsertAndGetIdAsync(entity);
            }

            return new BookingSaveOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                bkg_consign_no = entity.bkg_consign_no,
            };
        }

        private async Task<string> GetRequiredOrgHeaderPkForQueryPage()
        {
            var session = await _sessionManager.UserSession();
            return session?.org_header_pk;
        }

        private async Task<string> GetRequiredOrgHeaderPk()
        {
            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                throw new AppException("User organization not found.");
            }

            return orgHeaderPk;
        }
    }
}
