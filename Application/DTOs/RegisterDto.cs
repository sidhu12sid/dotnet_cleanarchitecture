using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record RegisterRequest(string FullName, string Email, string Password);

    public record RegisterResponse(int Id, string FullName, string Email, string Role, string Message);
}
