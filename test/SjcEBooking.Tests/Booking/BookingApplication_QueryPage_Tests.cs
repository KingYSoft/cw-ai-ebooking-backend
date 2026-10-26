using SjcEBooking.Application.Booking;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.Booking
{
    public class BookingApplication_QueryPage_Tests
    {
        [Fact]
        public void ApplyBookings_Should_Filter_By_Current_Organization_Active_And_Allowed_Fields()
        {
            var bookings = new[]
            {
                new EBOOKING_BKG_BOOKING
                {
                    Id = 1,
                    pk = "booking-1",
                    bkg_org_header_pk = "org-1",
                    bkg_is_cancelled = 0,
                    bkg_booking_reference = "REF-001",
                    bkg_consign_no = "SJC-001",
                    bkg_status = "Draft",
                },
                new EBOOKING_BKG_BOOKING
                {
                    Id = 2,
                    pk = "booking-2",
                    bkg_org_header_pk = "org-2",
                    bkg_is_cancelled = 0,
                    bkg_booking_reference = "REF-001",
                    bkg_consign_no = "SJC-002",
                    bkg_status = "Submit",
                },
                new EBOOKING_BKG_BOOKING
                {
                    Id = 3,
                    pk = "booking-3",
                    bkg_org_header_pk = "org-1",
                    bkg_is_cancelled = 1,
                    bkg_booking_reference = "REF-001",
                    bkg_consign_no = "SJC-003",
                },
            }.AsQueryable();

            var result = BookingApplication.ApplyBookings(bookings, new BookingQueryPageInput
            {
                filters =
                {
                    new BookingQueryPageInputDto { key = "bkg_booking_reference", op = "Contain", val = "REF" },
                    new BookingQueryPageInputDto { key = "bkg_org_header_pk", op = "=", val = "org-2" },
                },
            }, new UserSessionInfoDto(), "org-1").ToList();

            result.Count.ShouldBe(1);
            result.Single().Id.ShouldBe(1);
        }

        [Fact]
        public void ApplyBookings_Should_Map_Active_Status_In_Filter_To_Booking_Status()
        {
            var bookings = new[]
            {
                new EBOOKING_BKG_BOOKING
                {
                    Id = 1,
                    pk = "booking-1",
                    bkg_org_header_pk = "org-1",
                    bkg_is_cancelled = 0,
                    bkg_status = "Draft",
                },
                new EBOOKING_BKG_BOOKING
                {
                    Id = 2,
                    pk = "booking-2",
                    bkg_org_header_pk = "org-1",
                    bkg_is_cancelled = 0,
                    bkg_status = "Submit",
                },
                new EBOOKING_BKG_BOOKING
                {
                    Id = 3,
                    pk = "booking-3",
                    bkg_org_header_pk = "org-1",
                    bkg_is_cancelled = 0,
                    bkg_status = "Release",
                },
            }.AsQueryable();

            var result = BookingApplication.ApplyBookings(bookings, new BookingQueryPageInput
            {
                filters =
                {
                    new BookingQueryPageInputDto
                    {
                        key = "active_status",
                        op = "In",
                        val = "Saved,Request for Approve",
                    },
                },
            }, new UserSessionInfoDto(), "org-1").ToList();

            result.Select(x => x.bkg_status).ShouldBe(new[] { "Draft", "Submit" });
        }
    }
}
