namespace UmrahBookingSystem.Application.DTOs.Common
{
    // Stream, not IFormFile: Application must not depend on ASP.NET (UBS-51 decision).
    public sealed record ImageUploadDto(Stream Content, string FileName);
}