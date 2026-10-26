
using System;

namespace SjcEBooking.DomainService.Share.Po
{
    public interface IPk
    {
        string pk { get; set; }
    }
    public interface ICreateUser
    {
        string create_user { get; set; }
    }

    public interface ILastModifyUser
    {
        string last_modify_user { get; set; }
    }
}
