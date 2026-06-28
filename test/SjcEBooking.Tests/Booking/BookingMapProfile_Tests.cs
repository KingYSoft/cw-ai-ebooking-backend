using AutoMapper;
using SjcEBooking.Application.Booking;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System;
using Xunit;

namespace SjcEBooking.Tests.Booking
{
    public class BookingMapProfile_Tests
    {
        [Fact]
        public void BookingSaveInput_Profile_Should_Map_Fields_Without_Update_Protection()
        {
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<BookingMapProfile>()).CreateMapper();
            var entity = new EBOOKING_BKG_BOOKING
            {
                Id = 10,
                pk = "original-pk",
                bkg_org_header_pk = "org-1",
                bkg_is_cancelled = 0,
                create_user = "creator",
                CreatorUserId = 100,
                CreationTime = new DateTime(2026, 1, 1),
                bkg_booking_reference = "OLD",
            };

            mapper.Map(new BookingSaveInput
            {
                Id = 99,
                pk = "changed-pk",
                bkg_org_header_pk = "org-2",
                bkg_is_cancelled = 1,
                create_user = "changed-creator",
                bkg_booking_reference = "NEW",
            }, entity);

            entity.pk.ShouldBe("changed-pk");
            entity.bkg_org_header_pk.ShouldBe("org-2");
            entity.bkg_is_cancelled.ShouldBe(1);
            entity.create_user.ShouldBe("changed-creator");
            entity.bkg_booking_reference.ShouldBe("NEW");
        }
    }
}
