using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Staffs.DTOs
{
    internal record StaffResponse(
        long Id,
        string Username,
        string LastName,
        string FirstName,
        UserRole Role
        )
    {
        public static StaffResponse ToResponse(Staff e)
        {
            return new StaffResponse(
                e.Id,
                e.Username,
                e.LastName,
                e.FirstName,
                e.Role
                );
        }
    }
}
