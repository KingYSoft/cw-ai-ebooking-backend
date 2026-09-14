using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Dashboard.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dashboard
{
    public class DashboardApplication : SjcEBookingApplicationBase, IDashboardApplication
    {
        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;

        public DashboardApplication(IRepositoryService repositoryService, ISessionManager sessionManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
        }

        public async Task<DashboardBookingAnalysisOutput> GetBookingAnalysis(string period)
        {
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk;
            var output = new DashboardBookingAnalysisOutput();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return output;
            }

            var query = _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0);

            output.total_count = await query.CountAsync();
            output.draft_count = await CountStatus(query, "Draft");
            output.submit_count = await CountStatus(query, "Submit");
            output.release_count = await CountStatus(query, "Release");
            output.si_submit_count = await CountStatus(query, "SI_Submit");
            output.cancelled_count = await CountStatus(query, "Cancel");

            var today = DateTime.Today;
            output.daily_count = await query.CountAsync(x => x.CreationTime >= today);
            output.weekly_count = await query.CountAsync(x => x.CreationTime >= today.AddDays(-6));
            output.monthly_count = await query.CountAsync(x => x.CreationTime >= today.AddDays(-29));

            var analysisQuery = query;
            if (string.Equals(period, "last3Months", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= today.AddDays(-89));
            }
            else if (string.Equals(period, "thisYear", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= new DateTime(today.Year, 1, 1));
            }
            else if (string.Equals(period, "lastMonth", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= today.AddDays(-29));
            }

            var analysisBookingPks = await analysisQuery.Select(x => x.pk).ToListAsync();
            var consigneeNames = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => analysisBookingPks.Contains(x.add_parent_id)
                    && x.add_parent_table_code == "EBOOKING_BKG"
                    && x.add_address_type == "CONSIGNEE"
                    && x.add_is_active == 1)
                .Select(x => x.add_address_name)
                .ToListAsync();
            output.booking_analysis = consigneeNames
                .Select(x => string.IsNullOrWhiteSpace(x) ? "—" : x.Trim())
                .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Select(x => new DashboardConsigneeAnalysisOutput
                {
                    consignee_name = x.Key,
                    count = x.Count(),
                })
                .OrderByDescending(x => x.count)
                .ToList();

            var latestBookings = await query
                .OrderByDescending(x => x.CreationTime)
                .ThenByDescending(x => x.Id)
                .Take(10)
                .ToListAsync();
            output.latest_bookings = ObjectMapper.Map<List<SjcEBooking.Application.Po.Dto.EbookingBkgBookingDtoOutput>>(latestBookings);

            var latestBookingPks = latestBookings
                .Select(x => x.pk)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            if (latestBookingPks.Count > 0)
            {
                var latestConsignees = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                    .Where(x => latestBookingPks.Contains(x.add_parent_id)
                        && x.add_parent_table_code == "EBOOKING_BKG"
                        && x.add_address_type == "CONSIGNEE"
                        && x.add_is_active == 1)
                    .Select(x => new { x.add_parent_id, x.add_address_name })
                    .ToListAsync();
                var consigneeByBooking = latestConsignees
                    .GroupBy(x => x.add_parent_id)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(a => a.add_address_name)
                            .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a)));

                var latestPackings = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => latestBookingPks.Contains(x.pac_bkg) && x.pac_is_active == 1)
                    .Select(x => new
                    {
                        x.pac_bkg,
                        x.pac_container_type,
                        x.pac_container_count,
                    })
                    .ToListAsync();
                var containerSummaryByBooking = latestPackings
                    .Where(x => !string.IsNullOrWhiteSpace(x.pac_bkg))
                    .GroupBy(x => x.pac_bkg)
                    .ToDictionary(
                        x => x.Key,
                        x => x
                            .Where(p => !string.IsNullOrWhiteSpace(p.pac_container_type))
                            .Select(p => new SjcEBooking.Application.Po.Dto.EbookingBkgContainerSummaryDto
                            {
                                pac_container_type = p.pac_container_type,
                                pac_container_count = p.pac_container_count,
                            })
                            .ToList());

                foreach (var booking in output.latest_bookings)
                {
                    if (!string.IsNullOrWhiteSpace(booking.pk)
                        && consigneeByBooking.TryGetValue(booking.pk, out var consigneeName))
                    {
                        booking.consignee_name = consigneeName?.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(booking.pk)
                        && containerSummaryByBooking.TryGetValue(booking.pk, out var containerSummary))
                    {
                        booking.container_summary = containerSummary;
                    }
                }
            }

            return output;
        }

        private static Task<int> CountStatus(
            IQueryable<DomainService.Share.Po.EBOOKING_BKG_BOOKING> query,
            string status)
        {
            return query.CountAsync(x => x.bkg_status == status);
        }
    }
}
