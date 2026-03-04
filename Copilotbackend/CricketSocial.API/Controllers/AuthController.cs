using CricketSocial.API.Models.DTOs;
using CricketSocial.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CricketSocial.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>POST /api/v1/auth/register — Replaces msgType 3 (ADD_USER) & 375 (REGISTRATION)</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return Created("", result);
    }

    /// <summary>POST /api/v1/auth/login — Replaces msgType 6 (USER_LOGIN)</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(result);
    }

    /// <summary>POST /api/v1/auth/forgot-password — Replaces msgType 18 (FORGOT_PASSWORD)</summary>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        await _authService.ForgotPasswordAsync(request);
        return Ok(new { message = "If the email exists, a reset code has been sent." });
    }

    /// <summary>POST /api/v1/auth/reset-password — Replaces msgType 19 (RESET_PASSWORD)</summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        await _authService.ResetPasswordAsync(request);
        return Ok(new { message = "Password reset successfully." });
    }

    /// <summary>POST /api/v1/auth/verify-otp — Replaces msgType 20 (CODE_VERIFY) & 376 (RESEND_OTP)</summary>
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request)
    {
        var result = await _authService.VerifyOtpAsync(request);
        return result ? Ok(new { verified = true }) : BadRequest(new { verified = false });
    }

    /// <summary>POST /api/v1/auth/send-phone-otp — Send OTP to mobile number via SMS</summary>
    [HttpPost("send-phone-otp")]
    public async Task<IActionResult> SendPhoneOtp(SendPhoneOtpRequest request)
    {
        await _authService.SendPhoneOtpAsync(request);
        return Ok(new { message = "OTP sent to phone number." });
    }

    /// <summary>POST /api/v1/auth/verify-phone-otp — Verify SMS OTP code</summary>
    [HttpPost("verify-phone-otp")]
    public async Task<IActionResult> VerifyPhoneOtp(VerifyPhoneOtpRequest request)
    {
        var result = await _authService.VerifyPhoneOtpAsync(request);
        return result ? Ok(new { verified = true }) : BadRequest(new { verified = false });
    }

}
