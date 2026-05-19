using System;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using BookStoresWebAPI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace BookStoresWebAPI.Handlers;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
  private readonly BookStoresDbContext _context;
  public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock, BookStoresDbContext context) : base(options, logger, encoder, clock)
  {
    _context = context;
  }

  protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
  {

    if (!Request.Headers.ContainsKey("Authorization"))
      return AuthenticateResult.Fail("Missing Authorization Header");
    try
    {
      var authenticationHeaderValue = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
      var bytes = Convert.FromBase64String(authenticationHeaderValue.Parameter);
      string[] credentials = Encoding.UTF8.GetString(bytes).Split(":");
      string emailAddress = credentials[0];
      string password = credentials[1];

      User user = _context.Users.Where(u => u.EmailAddress == emailAddress && u.Password == password).FirstOrDefault();
      if (user == null)
        return AuthenticateResult.Fail("Invalid Email Address or Password");
      else
      {
        var claims = new[] { new Claim(ClaimTypes.Name, user.EmailAddress) };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);
        return AuthenticateResult.Success(ticket);
      }
    }
    catch (Exception)
    {

      return AuthenticateResult.Fail("error has occurred");
    }
  }
}
